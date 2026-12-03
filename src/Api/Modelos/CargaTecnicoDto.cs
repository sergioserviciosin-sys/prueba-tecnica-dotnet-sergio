namespace Api.Modelos;

public class CargaTecnicoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Especialidad { get; set; }
    public bool Activo { get; set; }
    public int SolicitudesActivas { get; set; }
    public int TotalVisitas { get; set; }
    public decimal CostoTotal { get; set; }
}