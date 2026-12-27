using MagicVilla.API.Models;

namespace MagicVilla.API.Repository.Interfaces;

public interface IVilaRepository
{
    Task<List<Vila>> ListarAsync(CancellationToken ct);
    Task<Vila?> ObterAsync(int id, CancellationToken ct);
    Task CriarAsync(Vila vila, CancellationToken ct);
    Task SalvarAsync(CancellationToken ct);
    Task ExcluirAsync(Vila vila, CancellationToken ct);
}
