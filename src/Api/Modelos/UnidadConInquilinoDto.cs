namespace Api.Modelos;

public class UnidadConInquilinoDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public int Piso { get; set; }
    public decimal RentaMensual { get; set; }
    public int? InquilinoId { get; set; }
    public string? InquilinoNombre { get; set; }
    public DateTime? ContratoInicio { get; set; }
}