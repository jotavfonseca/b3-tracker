using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;
using B3Tracker.Domain.Assets;
using B3Tracker.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace B3Tracker.Api.IntegrationTests.Assets;

[Trait("Category", "Integration")]
public sealed class UnitOfWorkTests(PostgresApiFactory factory) : IClassFixture<PostgresApiFactory>
{
    [Fact]
    public async Task Save_turns_a_unique_index_violation_into_a_conflict()
    {
        var ct = TestContext.Current.CancellationToken;
        await SaveAsync(Asset.Create(Ticker.Create("ITUB4"), AssetType.Stock), ct);

        // Simula a corrida: a segunda gravação passa direto, sem a checagem do caso de uso.
        await Assert.ThrowsAsync<ConflictException>(
            () => SaveAsync(Asset.Create(Ticker.Create("ITUB4"), AssetType.Stock), ct));
    }

    private async Task SaveAsync(Asset asset, CancellationToken ct)
    {
        using var scope = factory.Api.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Assets.Add(asset);
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(ct);
    }
}
