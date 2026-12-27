using System.ComponentModel.DataAnnotations;

namespace MagicVilla.API.Models.DTO;

public class VilaDTO : DadosVila
{
    [Required, Range(1, int.MaxValue)]
    public int Id { get; init; }

    public static VilaDTO De(Vila vila) => new()
    {
        Id = vila.Id,
        Nome = vila.Nome,
        Detalhes = vila.Detalhes,
        Tarifa = vila.Tarifa,
        MetrosQuadrados = vila.MetrosQuadrados,
        Ocupacao = vila.Ocupacao,
        UrlDaImagem = vila.UrlDaImagem,
        Comodidade = vila.Comodidade
    };
}
