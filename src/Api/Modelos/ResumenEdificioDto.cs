namespace Api.Modelos;

public class ResumenEdificioDto
{
    public int EdificioId { get; set; }
    public string Edificio { get; set; } = string.Empty;
    public int TotalUnidades { get; set; }
    public int UnidadesOcupadas { get; set; }
    public int TotalSolicitudes { get; set; }
    public int SolicitudesActivas { get; set; }
    public decimal CostoTotalVisitas { get; set; }
}