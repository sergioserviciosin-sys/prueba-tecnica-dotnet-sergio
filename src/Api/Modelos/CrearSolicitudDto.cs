using System.ComponentModel.DataAnnotations;

namespace Api.Modelos;

public class CrearSolicitudDto
{
    [Range(1, int.MaxValue)]
    public int UnidadId { get; set; }

    [Range(1, int.MaxValue)]
    public int InquilinoId { get; set; }

    [Required]
    [StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descripcion { get; set; }
}