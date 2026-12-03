namespace Api.Modelos;

public class PaginaDto<T>
{
    public int Pagina { get; set; }
    public int TamanoPagina { get; set; }
    public int Total { get; set; }
    public int TotalPaginas { get; set; }
    public List<T> Items { get; set; } = new();
}