using System.ComponentModel.DataAnnotations;

namespace MagicVilla.API.Models.DTO;

public class DadosVila
{
    [Required(ErrorMessage = "Informe o nome da vila.")]
    [MaxLength(50, ErrorMessage = "O nome pode ter até 50 caracteres.")]
    public string Nome { get; set; } = "";

    public string? Detalhes { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "A tarifa deve estar entre 0,01 e 999.999.999,99.")]
    public decimal Tarifa { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "A área deve ser de pelo menos 1 m².")]
    public int MetrosQuadrados { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "A ocupação deve ser de pelo menos uma pessoa.")]
    public int Ocupacao { get; set; }

    [Required(ErrorMessage = "Informe o endereço da imagem.")]
    [Url(ErrorMessage = "Informe uma URL válida para a imagem.")]
    public string UrlDaImagem { get; set; } = "";

    public string? Comodidade { get; set; }

    public Vila Criar() => new()
    {
        Nome = Nome,
        Detalhes = Detalhes,
        Tarifa = Tarifa,
        MetrosQuadrados = MetrosQuadrados,
        Ocupacao = Ocupacao,
        UrlDaImagem = UrlDaImagem,
        Comodidade = Comodidade
    };

    public void AplicarEm(Vila vila)
    {
        vila.Nome = Nome;
        vila.Detalhes = Detalhes;
        vila.Tarifa = Tarifa;
        vila.MetrosQuadrados = MetrosQuadrados;
        vila.Ocupacao = Ocupacao;
        vila.UrlDaImagem = UrlDaImagem;
        vila.Comodidade = Comodidade;
        vila.DataAtualizacao = DateTime.UtcNow;
    }
}
