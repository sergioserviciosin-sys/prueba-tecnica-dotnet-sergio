namespace Api.Modelos;

public class HistorialInquilinoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public List<ContratoHistorialDto> Contratos { get; set; } = new();
    public List<SolicitudHistorialDto> Solicitudes { get; set; } = new();
}

public class ContratoHistorialDto
{
    public int Id { get; set; }
    public string Edificio { get; set; } = string.Empty;
    public string Unidad { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public bool Vigente { get; set; }
}

public class SolicitudHistorialDto
{
    public int Id { get; set; }
    public string Edificio { get; set; } = string.Empty;
    public string Unidad { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaCierre { get; set; }
    public int TotalVisitas { get; set; }
    public decimal CostoTotal { get; set; }
}