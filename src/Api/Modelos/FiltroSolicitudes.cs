namespace Api.Modelos;

public class FiltroSolicitudes
{
    public string? Estado { get; set; }
    public int? EdificioId { get; set; }
    public int? TecnicoId { get; set; }
    public int? InquilinoId { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanoPagina { get; set; } = 20;
}