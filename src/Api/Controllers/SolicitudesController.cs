using Api.Datos;
using Api.Modelos;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Api.Controllers;

[ApiController]
[Route("api/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private static readonly string[] _lstEstadosValidos =
    {
        "Abierta", "Asignada", "EnProgreso", "Cerrada", "Cancelada"
    };

    private readonly FabricaConexion _fabrica;

    public SolicitudesController(FabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroSolicitudes filtro)
    {
        if (filtro.Pagina < 1)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Parametros invalidos",
                detail: "La página debe ser mayor a 0");
        }

        if (filtro.TamanoPagina < 1 || filtro.TamanoPagina > 100)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Parametros invalidos",
                detail: "El tamaño de pagina debe estar entre 1 y 100");
        }

        if (filtro.Estado != null && !_lstEstadosValidos.Contains(filtro.Estado))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Parametros invalidos",
                detail: "Estado no válido. Valores permitidos: " + string.Join(", ", _lstEstadosValidos));
        }

        var sFiltros = @"
            WHERE (@Estado IS NULL OR s.Estado = @Estado)
              AND (@EdificioId IS NULL OR u.EdificioId = @EdificioId)
              AND (@TecnicoId IS NULL OR s.TecnicoId = @TecnicoId)
              AND (@InquilinoId IS NULL OR s.InquilinoId = @InquilinoId)
              AND (@Desde IS NULL OR s.FechaCreacion >= @Desde)
              AND (@Hasta IS NULL OR s.FechaCreacion < DATEADD(DAY, 1, CAST(@Hasta AS DATE)))";

        var sConsulta = @"
            SELECT COUNT(1)
            FROM Solicitud s
            JOIN Unidad u ON u.Id = s.UnidadId
            " + sFiltros + @";

            SELECT s.Id,
                   e.Nombre AS Edificio,
                   u.Numero AS Unidad,
                   i.Nombre AS Inquilino,
                   t.Nombre AS Tecnico,
                   s.Titulo,
                   s.Estado,
                   s.FechaCreacion,
                   s.FechaCierre
            FROM Solicitud s
            JOIN Unidad u       ON u.Id = s.UnidadId
            JOIN Edificio e     ON e.Id = u.EdificioId
            JOIN Inquilino i    ON i.Id = s.InquilinoId
            LEFT JOIN Tecnico t ON t.Id = s.TecnicoId
            " + sFiltros + @"
            ORDER BY s.FechaCreacion DESC, s.Id DESC
            OFFSET @Desplazamiento ROWS
            FETCH NEXT @TamanoPagina ROWS ONLY;";

        var parametros = new
        {
            filtro.Estado,
            filtro.EdificioId,
            filtro.TecnicoId,
            filtro.InquilinoId,
            filtro.Desde,
            filtro.Hasta,
            filtro.TamanoPagina,
            Desplazamiento = (filtro.Pagina - 1) * filtro.TamanoPagina
        };

        await using var cnConexion = _fabrica.Crear();

        using var gridResultados = await cnConexion.QueryMultipleAsync(sConsulta, parametros);

        var iTotal = await gridResultados.ReadFirstAsync<int>();
        var lstItems = await gridResultados.ReadAsync<SolicitudResumenDto>();

        var pagina = new PaginaDto<SolicitudResumenDto>
        {
            Pagina = filtro.Pagina,
            TamanoPagina = filtro.TamanoPagina,
            Total = iTotal,
            TotalPaginas = (int)Math.Ceiling(iTotal / (double)filtro.TamanoPagina),
            Items = lstItems.ToList()
        };

        return Ok(pagina);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId([FromRoute(Name = "id")] int iSolicitudId)
    {
        await using var cnConexion = _fabrica.Crear();

        var solicitud = await ConsultarSolicitudAsync(cnConexion, iSolicitudId);

        if (solicitud == null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Solicitud no encontrada",
                detail: $"No existe la solicitud {iSolicitudId}");
        }

        return Ok(solicitud);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearSolicitudDto dto)
    {
        await using var cnConexion = _fabrica.Crear();

        // La unidad debe existir
        var iUnidades = await cnConexion.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM Unidad WHERE Id = @UnidadId",
            new { dto.UnidadId });

        if (iUnidades == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Unidad no encontrada",
                detail: $"No existe la unidad {dto.UnidadId}");
        }

        // El inquilino debe existir
        var iInquilinos = await cnConexion.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM Inquilino WHERE Id = @InquilinoId",
            new { dto.InquilinoId });

        if (iInquilinos == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Inquilino no encontrado",
                detail: $"No existe el inquilino {dto.InquilinoId}");
        }

        var sContratoVigente = @"
            SELECT COUNT(1)
            FROM Contrato
            WHERE UnidadId = @UnidadId
              AND InquilinoId = @InquilinoId
              AND Vigente = 1";

        var iContratos = await cnConexion.ExecuteScalarAsync<int>(
            sContratoVigente,
            new { dto.UnidadId, dto.InquilinoId });

        if (iContratos == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Regla de negocio incumplida",
                detail: "Solo el inquilino con contrato vigente en la unidad puede crear una solicitud");
        }

        var sInsert = @"
            INSERT INTO Solicitud (UnidadId, InquilinoId, Titulo, Descripcion)
            OUTPUT INSERTED.Id
            VALUES (@UnidadId, @InquilinoId, @Titulo, @Descripcion)";

        var iNuevoId = await cnConexion.ExecuteScalarAsync<int>(
            sInsert,
            new { dto.UnidadId, dto.InquilinoId, dto.Titulo, dto.Descripcion });

        var solicitudCreada = await ConsultarSolicitudAsync(cnConexion, iNuevoId);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = iNuevoId }, solicitudCreada);
    }

    private static async Task<SolicitudResumenDto?> ConsultarSolicitudAsync(
        SqlConnection cnConexion,
        int iSolicitudId)
    {
        var sConsulta = @"
            SELECT s.Id,
                   e.Nombre AS Edificio,
                   u.Numero AS Unidad,
                   i.Nombre AS Inquilino,
                   t.Nombre AS Tecnico,
                   s.Titulo,
                   s.Estado,
                   s.FechaCreacion,
                   s.FechaCierre
            FROM Solicitud s
            JOIN Unidad u       ON u.Id = s.UnidadId
            JOIN Edificio e     ON e.Id = u.EdificioId
            JOIN Inquilino i    ON i.Id = s.InquilinoId
            LEFT JOIN Tecnico t ON t.Id = s.TecnicoId
            WHERE s.Id = @SolicitudId";

        return await cnConexion.QueryFirstOrDefaultAsync<SolicitudResumenDto>(
            sConsulta,
            new { SolicitudId = iSolicitudId });
    }
}