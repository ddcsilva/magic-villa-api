using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using MagicVilla.API.Data;
using MagicVilla.API.Models.DTO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MagicVilla.Tests;

public sealed class VilasTests : IDisposable
{
    private readonly DirectoryInfo pasta = Directory.CreateTempSubdirectory("magicvilla-");
    private readonly WebApplicationFactory<Program> app;
    private readonly HttpClient client;

    public VilasTests()
    {
        var arquivo = Path.Combine(pasta.FullName, "teste.db");
        app = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseEnvironment("Development")
                .UseSetting("ConnectionStrings:MagicVillaConnection", $"Data Source={arquivo};Pooling=False"));
        client = app.CreateClient();
    }

    private static VilaDTO Exemplo(string nome = "Refúgio da Serra") => new()
    {
        Id = 1,
        Nome = nome,
        Tarifa = 450.75m,
        MetrosQuadrados = 80,
        Ocupacao = 3,
        UrlDaImagem = "https://example.org/serra.jpg"
    };

    private Task<HttpResponseMessage> Patch(string json, int id = 1) =>
        client.PatchAsync($"/api/Vilas/{id}", new StringContent(json, Encoding.UTF8, "application/json-patch+json"));

    [Fact]
    public async Task AplicaMigracoesEListaCincoVilasEmOrdem()
    {
        var vilas = await client.GetFromJsonAsync<VilaDTO[]>("/api/Vilas");
        Assert.Equal([1, 2, 3, 4, 5], vilas!.Select(v => v.Id));
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MagicVillaContext>();
        Assert.Equal(pasta.FullName, Path.GetDirectoryName(db.Database.GetDbConnection().DataSource));
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task CadastroRetornaLocalizacaoEPermiteConsultarEditarEExcluir()
    {
        var resposta = await client.PostAsJsonAsync("/api/Vilas", Exemplo());
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var url = resposta.Headers.Location!;
        var criada = await client.GetFromJsonAsync<VilaDTO>(url);
        Assert.Equal(450.75m, criada!.Tarifa);
        Assert.True(criada.Id > 5);
        criada.Ocupacao = 5;
        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync(url, criada)).StatusCode);
        Assert.Equal(5, (await client.GetFromJsonAsync<VilaDTO>(url))!.Ocupacao);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task PatchAlteraSomenteATarifaEPreservaDataCriacao()
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MagicVillaContext>();
        var antes = await db.Vilas.AsNoTracking().SingleAsync(v => v.Id == 1);
        var resposta = await Patch("""[{"op":"replace","path":"/tarifa","value":850.50}]""");
        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        var depois = await db.Vilas.AsNoTracking().SingleAsync(v => v.Id == 1);
        Assert.Equal(850.50m, depois.Tarifa);
        Assert.Equal(antes.Nome, depois.Nome);
        Assert.Equal(antes.DataCriacao, depois.DataCriacao);
        Assert.True(depois.DataAtualizacao > antes.DataAtualizacao);
    }

    [Theory]
    [InlineData("""{"op":"remove","path":"/nome"}""")]
    [InlineData("""{"op":"replace","path":"/id","value":42}""")]
    [InlineData("""{"op":"replace","path":"/ocupacao","value":0}""")]
    [InlineData("""{"op":"replace","path":"/tarifa","value":"abc"}""")]
    [InlineData("""{"op":"test","path":"/nome","value":"outra vila"}""")]
    public async Task PatchComFalhaDescartaTodasAsAlteracoes(string operacao)
    {
        var antes = await client.GetStringAsync("/api/Vilas/1");
        var resposta = await Patch($$"""[{"op":"replace","path":"/tarifa","value":123},{{operacao}}]""");
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal(antes, await client.GetStringAsync("/api/Vilas/1"));
    }

    [Fact]
    public async Task ImpedeNomeDuplicadoNoPostPutEPatch()
    {
        var repetido = Exemplo("  VISTA do lago  ");
        var post = await client.PostAsJsonAsync("/api/Vilas", repetido);
        var put = await client.PutAsJsonAsync("/api/Vilas/1", repetido);
        var patch = await Patch("""[{"op":"replace","path":"/nome","value":"vista do lago"}]""");
        foreach (var resposta in new[] { post, put, patch })
            Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        Assert.Equal("Vista da Piscina", (await client.GetFromJsonAsync<VilaDTO>("/api/Vilas/1"))!.Nome);
    }

    [Fact]
    public async Task RejeitaIdsInvalidosOuDivergentes()
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/Vilas/0")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/api/Vilas/2", Exemplo())).StatusCode);
    }

    [Fact]
    public async Task Retorna404ParaRegistroInexistente()
    {
        await client.DeleteAsync("/api/Vilas/1");
        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsJsonAsync("/api/Vilas/1", Exemplo())).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Patch("""[{"op":"remove","path":"/detalhes"}]""")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync("/api/Vilas/1")).StatusCode);
    }

    [Theory]
    [InlineData("nome", " ")]
    [InlineData("tarifa", -1)]
    [InlineData("metrosQuadrados", 0)]
    [InlineData("ocupacao", 0)]
    [InlineData("urlDaImagem", "invalida")]
    public async Task ValidaCamposObrigatorios(string campo, object valor)
    {
        var dados = JsonNode.Parse(await JsonContent.Create(Exemplo()).ReadAsStringAsync())!;
        dados[campo] = JsonValue.Create(valor);
        var resposta = await client.PostAsJsonAsync("/api/Vilas", dados);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task ExemplosDoSwaggerSaoRequisicoesValidas()
    {
        var doc = await client.GetFromJsonAsync<JsonNode>("/swagger/v1/swagger.json");
        var schemas = doc!["components"]!["schemas"]!;
        var novo = schemas["DadosVila"]!["example"]!;
        Assert.Null(novo["id"]);
        var post = await client.PostAsJsonAsync("/api/Vilas", novo);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var patch = doc["paths"]!["/api/Vilas/{id}"]!["patch"]!["requestBody"]!["content"]!
            ["application/json-patch+json"]!["schema"]!["example"]!;
        Assert.Equal(HttpStatusCode.NoContent, (await Patch(patch.ToJsonString())).StatusCode);
    }

    [Fact]
    public async Task NomesComAcentosTambemSaoUnicos()
    {
        var cadastro = await client.PostAsJsonAsync("/api/Vilas", Exemplo("Chalé"));
        Assert.Equal(HttpStatusCode.Created, cadastro.StatusCode);
        var resposta = await client.PostAsJsonAsync("/api/Vilas", Exemplo("CHALÉ"));
        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<JsonNode>();
        Assert.Equal("Já existe uma vila com esse nome.", problema!["detail"]!.GetValue<string>());
    }

    public void Dispose()
    {
        client.Dispose();
        app.Dispose();
        pasta.Delete(recursive: true);
    }
}
