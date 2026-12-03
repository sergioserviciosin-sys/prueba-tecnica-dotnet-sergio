using System.ComponentModel.DataAnnotations;

namespace Api.Modelos;

public class CrearVisitaDto
{
    public DateTime? FechaVisita { get; set; }

    [StringLength(500)]
    public string? Notas { get; set; }

    [Range(0, 1000000)]
    public decimal Costo { get; set; }
}

public class VisitaDto
{
    public int Id { get; set; }
    public int SolicitudId { get; set; }
    public int TecnicoId { get; set; }
    public string Tecnico { get; set; } = string.Empty;
    public DateTime FechaVisita { get; set; }
    public string? Notas { get; set; }
    public decimal Costo { get; set; }
}