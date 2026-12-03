using Api.Datos;
using Api.Modelos;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/solicitudes/{solicitudId:int}/visitas")]
public class VisitasController : ControllerBase
{
    private readonly FabricaConexion _fabrica;

    public VisitasController(FabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromRoute(Name = "solicitudId")] int iSolicitudId)
    {
        await using var cnConexion = _fabrica.Crear();

        var iExiste = await cnConexion.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM Solicitud WHERE Id = @SolicitudId",
            new { SolicitudId = iSolicitudId });

        if (iExiste == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Solicitud no encontrada",
                detail: $"No existe la solicitud {iSolicitudId}");
        }

        var sConsulta = @"
            SELECT v.Id,
                   v.SolicitudId,
                   v.TecnicoId,
                   t.Nombre AS Tecnico,
                   v.FechaVisita,
                   v.Notas,
                   v.Costo
            FROM Visita v
            JOIN Tecnico t ON t.Id = v.TecnicoId
            WHERE v.SolicitudId = @SolicitudId
            ORDER BY v.FechaVisita";

        var lstVisitas = await cnConexion.QueryAsync<VisitaDto>(
            sConsulta,
            new { SolicitudId = iSolicitudId });

        return Ok(lstVisitas);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromRoute(Name = "solicitudId")] int iSolicitudId,
        [FromBody] CrearVisitaDto dto)
    {
        await using var cnConexion = _fabrica.Crear();

        var solicitud = await cnConexion.QueryFirstOrDefaultAsync<SolicitudFila>(
            "SELECT Estado, TecnicoId FROM Solicitud WHERE Id = @SolicitudId",
            new { SolicitudId = iSolicitudId });

        if (solicitud == null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Solicitud no encontrada",
                detail: $"No existe la solicitud {iSolicitudId}");
        }

        var bPermiteVisitas = solicitud.Estado == "Asignada" || solicitud.Estado == "EnProgreso";

        if (!bPermiteVisitas || solicitud.TecnicoId == null)
        {
            return Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Regla de negocio incumplida",
                detail: "La solicitud debe estar asignada o en progreso para registrar visitas");
        }

        var dtFechaVisita = dto.FechaVisita ?? DateTime.UtcNow;

        var sInsert = @"
            INSERT INTO Visita (SolicitudId, TecnicoId, FechaVisita, Notas, Costo)
            OUTPUT INSERTED.Id
            VALUES (@SolicitudId, @TecnicoId, @FechaVisita, @Notas, @Costo)";

        var iNuevoId = await cnConexion.ExecuteScalarAsync<int>(
            sInsert,
            new
            {
                SolicitudId = iSolicitudId,
                TecnicoId = solicitud.TecnicoId,
                FechaVisita = dtFechaVisita,
                dto.Notas,
                dto.Costo
            });

        var sConsulta = @"
            SELECT v.Id,
                   v.SolicitudId,
                   v.TecnicoId,
                   t.Nombre AS Tecnico,
                   v.FechaVisita,
                   v.Notas,
                   v.Costo
            FROM Visita v
            JOIN Tecnico t ON t.Id = v.TecnicoId
            WHERE v.Id = @VisitaId";

        var visitaCreada = await cnConexion.QueryFirstAsync<VisitaDto>(
            sConsulta,
            new { VisitaId = iNuevoId });

        return Created($"/api/solicitudes/{iSolicitudId}/visitas", visitaCreada);
    }

    private class SolicitudFila
    {
        public string Estado { get; set; } = string.Empty;
        public int? TecnicoId { get; set; }
    }
}