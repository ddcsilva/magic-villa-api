namespace MagicVilla.API.Models;

public class Vila
{
    public int Id { get; set; }
    public required string Nome
    {
        get;
        set
        {
            field = value.Trim();
            NomeNormalizado = field.Normalize().ToUpperInvariant();
        }
    }
    public string NomeNormalizado { get; private set; } = "";
    public string? Detalhes { get; set; }
    public decimal Tarifa { get; set; }
    public int MetrosQuadrados { get; set; }
    public int Ocupacao { get; set; }
    public required string UrlDaImagem { get; set; }
    public string? Comodidade { get; set; }
    public DateTime DataCriacao { get; init; } = DateTime.UtcNow;
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
}
