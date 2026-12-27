using System.Text.Json;
using MagicVilla.API.Models.DTO;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MagicVilla.API.OpenApi;

public sealed class ExemploVila : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema modelo || !typeof(DadosVila).IsAssignableFrom(context.Type))
            return;

        var exemplo = new VilaDTO
        {
            Id = 1,
            Nome = "Refúgio da Serra",
            Detalhes = "Vila com varanda e vista para o vale",
            Tarifa = 450.75m,
            MetrosQuadrados = 80,
            Ocupacao = 3,
            UrlDaImagem = "https://example.org/serra.jpg",
            Comodidade = "Lareira, cozinha e Wi-Fi"
        };
        modelo.Example = JsonSerializer.SerializeToNode(exemplo, context.Type, JsonSerializerOptions.Web);
    }
}
