using System.ComponentModel.DataAnnotations;

namespace Api.Modelos;

public class CambiarEstadoDto
{
    [Required]
    public string Estado { get; set; } = string.Empty;

    public int? TecnicoId { get; set; }
}

public class EstadoSolicitudDto
{
    public int Id { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int? TecnicoId { get; set; }
    public DateTime? FechaCierre { get; set; }
}