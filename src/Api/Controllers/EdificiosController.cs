using Api.Datos;
using Api.Modelos;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/edificios")]
public class EdificiosController : ControllerBase
{
    private readonly FabricaConexion _fabrica;

    public EdificiosController(FabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    [HttpGet("{id:int}/unidades")]
    public async Task<IActionResult> ObtenerUnidades([FromRoute(Name = "id")] int iEdificioId)
    {
        await using var cnConexion = _fabrica.Crear();

        var sExisteEdificio = "SELECT COUNT(1) FROM Edificio WHERE Id = @EdificioId";

        var iExiste = await cnConexion.ExecuteScalarAsync<int>(
            sExisteEdificio,
            new { EdificioId = iEdificioId });

        if (iExiste == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Edificio no encontrado",
                detail: $"No existe el edificio {iEdificioId}.");
        }

        var sConsulta = @"
            SELECT u.Id,
                   u.Numero,
                   u.Piso,
                   u.RentaMensual,
                   i.Id          AS InquilinoId,
                   i.Nombre      AS InquilinoNombre,
                   c.FechaInicio AS ContratoInicio
            FROM Unidad u
            LEFT JOIN Contrato c  ON c.UnidadId = u.Id AND c.Vigente = 1
            LEFT JOIN Inquilino i ON i.Id = c.InquilinoId
            WHERE u.EdificioId = @EdificioId
            ORDER BY u.Piso, u.Numero";

        var lstUnidades = await cnConexion.QueryAsync<UnidadConInquilinoDto>(
            sConsulta,
            new { EdificioId = iEdificioId });

        return Ok(lstUnidades);
    }

    [HttpGet("resumen")]
    public async Task<IActionResult> ObtenerResumen()
    {
        await using var cnConexion = _fabrica.Crear();

        var sConsulta = @"
            SELECT EdificioId,
                   Edificio,
                   TotalUnidades,
                   UnidadesOcupadas,
                   TotalSolicitudes,
                   SolicitudesActivas,
                   CostoTotalVisitas
            FROM VW_ResumenEdificio
            ORDER BY Edificio";

        var lstResumen = await cnConexion.QueryAsync<ResumenEdificioDto>(sConsulta);

        return Ok(lstResumen);
    }
}