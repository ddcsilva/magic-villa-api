using System.ComponentModel.DataAnnotations;
using MagicVilla.API.Models;
using MagicVilla.API.Models.DTO;
using MagicVilla.API.Repository.Interfaces;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;

namespace MagicVilla.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VilasController(IVilaRepository repository) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista as vilas por ordem de cadastro")]
    public async Task<ActionResult<IEnumerable<VilaDTO>>> ObterVilas(CancellationToken ct)
    {
        var vilas = await repository.ListarAsync(ct);
        return Ok(vilas.Select(VilaDTO.De).ToList());
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta uma vila pelo ID")]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType<VilaDTO>(200)]
    public async Task<ActionResult<VilaDTO>> ObterVila([Range(1, int.MaxValue)] int id, CancellationToken ct)
    {
        var vila = await repository.ObterAsync(id, ct);
        return vila is null ? NotFound() : Ok(VilaDTO.De(vila));
    }

    [HttpPost]
    [EndpointSummary("Cadastra uma vila e retorna sua URL no cabeçalho Location")]
    [ProducesResponseType<VilaDTO>(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<VilaDTO>> AdicionarVila(DadosVila dados, CancellationToken ct)
    {
        var vila = dados.Criar();
        await repository.CriarAsync(vila, ct);
        return CreatedAtAction(nameof(ObterVila), new { id = vila.Id }, VilaDTO.De(vila));
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Substitui os dados de uma vila")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> AtualizarVila([Range(1, int.MaxValue)] int id, VilaDTO dados, CancellationToken ct)
    {
        if (id != dados.Id)
            return Problem(statusCode: 400, detail: "O ID do corpo deve coincidir com o da URL.");

        var vila = await repository.ObterAsync(id, ct);
        if (vila is null) return NotFound();

        return await AtualizarAsync(vila, dados, ct);
    }

    [HttpPatch("{id:int}")]
    [Consumes("application/json-patch+json")]
    [EndpointSummary("Aplica uma sequência de alterações à vila")]
    [EndpointDescription("Use add, remove, replace ou test nos campos editáveis. Até 20 operações por requisição.")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [ProducesResponseType(415)]
    public async Task<IActionResult> AtualizarParcialmenteVila(
        [Range(1, int.MaxValue)] int id, JsonPatchDocument<DadosVila> patch, CancellationToken ct)
    {
        if (patch.Operations.Count is < 1 or > 20 || patch.Operations.Any(op =>
            op is null || op.op is not ("add" or "remove" or "replace" or "test") ||
            op.path is not ("/nome" or "/detalhes" or "/tarifa" or "/metrosQuadrados" or
                "/ocupacao" or "/urlDaImagem" or "/comodidade")))
        {
            return Problem(statusCode: 400, detail: "Quantidade, operação ou caminho de JSON Patch inválido.");
        }

        var vila = await repository.ObterAsync(id, ct);
        if (vila is null) return NotFound();

        // A entidade rastreada só recebe as alterações depois de validar todo o documento.
        var dados = VilaDTO.De(vila);
        patch.ApplyTo(dados, erro => ModelState.AddModelError("patch", erro.ErrorMessage));
        if (!ModelState.IsValid || !TryValidateModel(dados)) return ValidationProblem(ModelState);

        return await AtualizarAsync(vila, dados, ct);
    }

    private async Task<IActionResult> AtualizarAsync(Vila vila, DadosVila dados, CancellationToken ct)
    {
        dados.AplicarEm(vila);
        await repository.SalvarAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Exclui uma vila")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RemoverVila([Range(1, int.MaxValue)] int id, CancellationToken ct)
    {
        var vila = await repository.ObterAsync(id, ct);
        if (vila is null) return NotFound();

        await repository.ExcluirAsync(vila, ct);
        return NoContent();
    }
}
