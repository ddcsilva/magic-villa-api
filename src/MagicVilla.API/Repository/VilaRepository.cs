using MagicVilla.API.Data;
using MagicVilla.API.Models;
using MagicVilla.API.Repository.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MagicVilla.API.Repository;

public class VilaRepository(MagicVillaContext context) : IVilaRepository
{
    public Task<List<Vila>> ListarAsync(CancellationToken ct) =>
        context.Vilas.AsNoTracking().OrderBy(v => v.Id).ToListAsync(ct);

    public Task<Vila?> ObterAsync(int id, CancellationToken ct) =>
        context.Vilas.SingleOrDefaultAsync(v => v.Id == id, ct);

    public Task CriarAsync(Vila vila, CancellationToken ct)
    {
        context.Vilas.Add(vila);
        return SalvarAsync(ct);
    }

    public Task ExcluirAsync(Vila vila, CancellationToken ct)
    {
        context.Vilas.Remove(vila);
        return SalvarAsync(ct);
    }

    public async Task SalvarAsync(CancellationToken ct)
    {
        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // SQLITE_CONSTRAINT_UNIQUE no índice de nomes, inclusive em gravações simultâneas.
            throw new NomeDuplicadoException(ex);
        }
    }
}
