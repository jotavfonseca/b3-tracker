using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace B3Tracker.Infrastructure.Persistence;

internal sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        // Duas requisições simultâneas passam pela checagem do caso de uso; o índice único decide.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflictException("O registro já existe.");
        }
    }
}
