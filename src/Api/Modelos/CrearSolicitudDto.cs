using System.ComponentModel.DataAnnotations;

namespace Api.Modelos;

public class CrearSolicitudDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La unidad es obligatoria")]
    public int UnidadId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El inquilino es obligatorio")]
    public int InquilinoId { get; set; }

    [Required(ErrorMessage = "El titulo es obligatorio")]
    [StringLength(150, ErrorMessage = "El titulo no puede pasar de 150 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "La descripcion no puede pasar de 1000 caracteres")]
    public string? Descripcion { get; set; }
}