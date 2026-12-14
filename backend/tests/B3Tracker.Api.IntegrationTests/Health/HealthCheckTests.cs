using System.Net;

namespace B3Tracker.Api.IntegrationTests.Health;

[Trait("Category", "Integration")]
public sealed class HealthCheckTests(PostgresApiFactory factory) : IClassFixture<PostgresApiFactory>
{
    [Fact]
    public async Task Health_returns_200_when_database_is_reachable()
    {
        var client = factory.Api.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Health_returns_503_when_database_is_unreachable()
    {
        // Porta 1 não tem Postgres: a conexão é recusada na hora.
        await using var api = new ApiFactory("Host=localhost;Port=1;Database=none;Username=none;Password=none;Timeout=2");
        var client = api.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
