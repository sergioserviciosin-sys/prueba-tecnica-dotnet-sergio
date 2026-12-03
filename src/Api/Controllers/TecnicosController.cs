using Api.Datos;
using Api.Modelos;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/tecnicos")]
public class TecnicosController : ControllerBase
{
    private readonly FabricaConexion _fabrica;

    public TecnicosController(FabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    [HttpGet("carga")]
    public async Task<IActionResult> ObtenerCarga([FromQuery] bool soloActivos = false)
    {
        await using var cnConexion = _fabrica.Crear();

        var sConsulta = @"
            SELECT t.Id,
                   t.Nombre,
                   t.Especialidad,
                   t.Activo,

                   (SELECT COUNT(*)
                    FROM Solicitud s
                    WHERE s.TecnicoId = t.Id
                      AND s.Estado IN ('Asignada', 'EnProgreso')) AS SolicitudesActivas,

                   (SELECT COUNT(*)
                    FROM Visita v
                    WHERE v.TecnicoId = t.Id) AS TotalVisitas,

                   (SELECT ISNULL(SUM(v.Costo), 0)
                    FROM Visita v
                    WHERE v.TecnicoId = t.Id) AS CostoTotal
            FROM Tecnico t
            WHERE (@SoloActivos = 0 OR t.Activo = 1)
            ORDER BY SolicitudesActivas DESC, t.Nombre";

        var lstCarga = await cnConexion.QueryAsync<CargaTecnicoDto>(
            sConsulta,
            new { SoloActivos = soloActivos });

        return Ok(lstCarga);
    }
}