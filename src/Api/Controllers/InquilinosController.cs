using Api.Datos;
using Api.Modelos;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/inquilinos")]
public class InquilinosController : ControllerBase
{
    private readonly FabricaConexion _fabrica;

    public InquilinosController(FabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    [HttpGet("{id:int}/historial")]
    public async Task<IActionResult> ObtenerHistorial([FromRoute(Name = "id")] int iInquilinoId)
    {
        await using var cnConexion = _fabrica.Crear();

        var sConsulta = @"
            SELECT Id, Nombre, Correo, Telefono
            FROM Inquilino
            WHERE Id = @InquilinoId;

            SELECT c.Id,
                   e.Nombre AS Edificio,
                   u.Numero AS Unidad,
                   c.FechaInicio,
                   c.FechaFin,
                   c.Vigente
            FROM Contrato c
            JOIN Unidad u   ON u.Id = c.UnidadId
            JOIN Edificio e ON e.Id = u.EdificioId
            WHERE c.InquilinoId = @InquilinoId
            ORDER BY c.FechaInicio DESC;

            SELECT s.Id,
                   e.Nombre AS Edificio,
                   u.Numero AS Unidad,
                   s.Titulo,
                   s.Estado,
                   s.FechaCreacion,
                   s.FechaCierre,
                   COUNT(v.Id)             AS TotalVisitas,
                   ISNULL(SUM(v.Costo), 0) AS CostoTotal
            FROM Solicitud s
            JOIN Unidad u      ON u.Id = s.UnidadId
            JOIN Edificio e    ON e.Id = u.EdificioId
            LEFT JOIN Visita v ON v.SolicitudId = s.Id
            WHERE s.InquilinoId = @InquilinoId
            GROUP BY s.Id, e.Nombre, u.Numero, s.Titulo, s.Estado,
                     s.FechaCreacion, s.FechaCierre
            ORDER BY s.FechaCreacion DESC;";

        using var gridResultados = await cnConexion.QueryMultipleAsync(
            sConsulta,
            new { InquilinoId = iInquilinoId });

        var historial = await gridResultados.ReadFirstOrDefaultAsync<HistorialInquilinoDto>();

        if (historial == null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Inquilino no encontrado",
                detail: $"No existe el inquilino {iInquilinoId}.");
        }

        var lstContratos = await gridResultados.ReadAsync<ContratoHistorialDto>();
        historial.Contratos = lstContratos.ToList();

        var lstSolicitudes = await gridResultados.ReadAsync<SolicitudHistorialDto>();
        historial.Solicitudes = lstSolicitudes.ToList();

        return Ok(historial);
    }
}