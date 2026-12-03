using Api.Datos;
using Api.Modelos;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/solicitudes/{solicitudId:int}/estado")]
public class EstadoSolicitudController : ControllerBase
{
    private readonly FabricaConexion _fabrica;

    public EstadoSolicitudController(FabricaConexion fabrica)
    {
        _fabrica = fabrica;
    }

    [HttpPatch]
    public async Task<IActionResult> Cambiar(
        [FromRoute(Name = "solicitudId")] int iSolicitudId,
        [FromBody] CambiarEstadoDto dto)
    {

        var lstEstados = new[] { "Abierta", "Asignada", "EnProgreso", "Cerrada", "Cancelada" };

        if (!lstEstados.Contains(dto.Estado))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Parametros invalidos",
                detail: "Estado no valido, valores permitidos: " + string.Join(", ", lstEstados));
        }

        await using var cnConexion = _fabrica.Crear();

        // La solicitud debe existir
        var sEstadoActual = await cnConexion.QueryFirstOrDefaultAsync<string>(
            "SELECT Estado FROM Solicitud WHERE Id = @SolicitudId",
            new { SolicitudId = iSolicitudId });

        if (sEstadoActual == null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Solicitud no encontrada",
                detail: $"No existe la solicitud {iSolicitudId}");
        }

        // El cambio de estado debe seguir el orden permitido
        if (!TransicionPermitida(sEstadoActual, dto.Estado))
        {
            return Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Regla de negocio incumplida",
                detail: $"No se puede pasar de {sEstadoActual} a {dto.Estado}");
        }

        // Para asignar se necesita un tecnico activo
        if (dto.Estado == "Asignada")
        {
            if (dto.TecnicoId == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Parametros invalidos",
                    detail: "Para asignar se requiere el tecnico");
            }

            var iTecnicosActivos = await cnConexion.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Tecnico WHERE Id = @TecnicoId AND Activo = 1",
                new { TecnicoId = dto.TecnicoId });

            if (iTecnicosActivos == 0)
            {
                return Problem(
                    statusCode: StatusCodes.Status422UnprocessableEntity,
                    title: "Regla de negocio incumplida",
                    detail: "El tecnico no existe o no esta activo");
            }
        }

        // Para cerrar se necesita al menos una visita
        if (dto.Estado == "Cerrada")
        {
            var iVisitas = await cnConexion.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Visita WHERE SolicitudId = @SolicitudId",
                new { SolicitudId = iSolicitudId });

            if (iVisitas == 0)
            {
                return Problem(
                    statusCode: StatusCodes.Status422UnprocessableEntity,
                    title: "Regla de negocio incumplida",
                    detail: "Para cerrar la solicitud se requiere al menos una visita");
            }
        }


        var sUpdate = "UPDATE Solicitud SET Estado = @Estado WHERE Id = @SolicitudId";

        if (dto.Estado == "Asignada")
        {
            sUpdate = "UPDATE Solicitud SET Estado = @Estado, TecnicoId = @TecnicoId WHERE Id = @SolicitudId";
        }

        if (dto.Estado == "Cerrada")
        {
            sUpdate = "UPDATE Solicitud SET Estado = @Estado, FechaCierre = SYSUTCDATETIME() WHERE Id = @SolicitudId";
        }

        await cnConexion.ExecuteAsync(
            sUpdate,
            new
            {
                Estado = dto.Estado,
                TecnicoId = dto.TecnicoId,
                SolicitudId = iSolicitudId
            });

        var resultado = await cnConexion.QueryFirstAsync<EstadoSolicitudDto>(
            "SELECT Id, Estado, TecnicoId, FechaCierre FROM Solicitud WHERE Id = @SolicitudId",
            new { SolicitudId = iSolicitudId });

        return Ok(resultado);
    }

    // Abierta, Asignada, EnProgreso, Cerrada
    // Cancelar solo se puede desde Abierta o Asignada
    private static bool TransicionPermitida(string sActual, string sNuevo)
    {
        if (sActual == "Abierta" && sNuevo == "Asignada")
        {
            return true;
        }

        if (sActual == "Asignada" && sNuevo == "EnProgreso")
        {
            return true;
        }

        if (sActual == "EnProgreso" && sNuevo == "Cerrada")
        {
            return true;
        }

        if ((sActual == "Abierta" || sActual == "Asignada") && sNuevo == "Cancelada")
        {
            return true;
        }

        return false;
    }
}