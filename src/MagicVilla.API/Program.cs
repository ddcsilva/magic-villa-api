using System.Text.Json.Nodes;
using MagicVilla.API.Data;
using MagicVilla.API.Models.DTO;
using MagicVilla.API.OpenApi;
using MagicVilla.API.Repository;
using MagicVilla.API.Repository.Interfaces;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MagicVillaContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MagicVillaConnection")));
builder.Services.AddScoped<IVilaRepository, VilaRepository>();
builder.Services.AddControllers(options => options.ReturnHttpNotAcceptable = true)
    .AddXmlDataContractSerializerFormatters();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen(options =>
{
    options.SchemaFilter<ExemploVila>();
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MagicVilla API",
        Version = "v1",
        Description = "Catálogo de vilas para hospedagem. Consulte tarifas, capacidade e comodidades ou atualize o cadastro."
    });
    options.MapType<JsonPatchDocument<DadosVila>>(() => new OpenApiSchema
    {
        Type = JsonSchemaType.Array,
        Items = new OpenApiSchema { Type = JsonSchemaType.Object },
        Example = JsonNode.Parse("""[{"op":"replace","path":"/tarifa","value":850.50}]""")
    });
});

var app = builder.Build();
app.UseExceptionHandler(handler => handler.Run(context =>
{
    var erro = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var resposta = erro switch
    {
        NomeDuplicadoException => Results.Problem(statusCode: 409, detail: erro.Message),
        DbUpdateConcurrencyException => Results.Problem(statusCode: 404, detail: "A vila foi excluída."),
        _ => Results.Problem(statusCode: 500)
    };
    return resposta.ExecuteAsync(context);
}));
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<MagicVillaContext>();
    await context.Database.MigrateAsync();

    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.Run();

public partial class Program;
