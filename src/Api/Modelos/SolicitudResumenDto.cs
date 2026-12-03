namespace Api.Modelos;

public class SolicitudResumenDto
{
    public int Id { get; set; }
    public string Edificio { get; set; } = string.Empty;
    public string Unidad { get; set; } = string.Empty;
    public string Inquilino { get; set; } = string.Empty;
    public string? Tecnico { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaCierre { get; set; }
}