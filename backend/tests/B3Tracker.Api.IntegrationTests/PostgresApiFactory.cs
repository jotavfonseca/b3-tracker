using B3Tracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace B3Tracker.Api.IntegrationTests;

/// <summary>
/// Api com um Postgres real em container, com as migrations aplicadas.
/// </summary>
public sealed class PostgresApiFactory : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17").Build();
    private ApiFactory? _api;

    public ApiFactory Api => _api ?? throw new InvalidOperationException("A Api ainda não foi iniciada.");

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();
        _api = new ApiFactory(_postgres.GetConnectionString());

        using var scope = _api.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_api is not null)
        {
            await _api.DisposeAsync();
        }

        await _postgres.DisposeAsync();
    }
}
