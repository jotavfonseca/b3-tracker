using System.Net;
using System.Text.Json;

namespace B3Tracker.Api.IntegrationTests.Assets;

// Os testes dividem o mesmo banco: cada um usa tickers próprios.
[Trait("Category", "Integration")]
public sealed class AssetsEndpointsTests(PostgresApiFactory factory) : IClassFixture<PostgresApiFactory>
{
    private readonly HttpClient _client = factory.Api.CreateClient();
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Post_creates_the_asset_with_the_normalized_ticker_and_returns_201_with_location()
    {
        var response = await _client.PostAsJsonAsync("/assets", new { ticker = " petr4 ", type = "Stock" }, Ct);
        var body = await ReadJsonAsync(response);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("PETR4", body.GetProperty("ticker").GetString());
        Assert.Equal("Stock", body.GetProperty("type").GetString());
        Assert.Equal($"/assets/{body.GetProperty("id").GetInt32()}", response.Headers.Location?.OriginalString);

        var fetched = await _client.GetAsync(response.Headers.Location, Ct);
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
    }

    [Theory]
    [InlineData("PETR")]
    [InlineData("PETR4F")]
    [InlineData("12345")]
    [InlineData("")]
    public async Task Post_rejects_an_invalid_ticker_with_400_naming_the_ticker_field(string ticker)
    {
        var response = await _client.PostAsJsonAsync("/assets", new { ticker, type = "Stock" }, Ct);

        await AssertValidationErrorAsync(response, "ticker");
    }

    [Fact]
    public async Task Post_returns_409_when_the_ticker_exists_even_with_different_case()
    {
        await _client.PostAsJsonAsync("/assets", new { ticker = "VALE3", type = "Stock" }, Ct);

        var response = await _client.PostAsJsonAsync("/assets", new { ticker = "vale3", type = "Stock" }, Ct);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("""{ "ticker": "WEGE3", "type": "Crypto" }""")]
    [InlineData("""{ "ticker": "WEGE3", "type": 0 }""")]
    [InlineData("""{ "ticker": "WEGE3" }""")]
    [InlineData("""{ "ticker": """)]
    public async Task Post_rejects_an_unknown_numeric_or_missing_type_or_malformed_json_with_400(string json)
    {
        var response = await _client.PostAsync("/assets", new StringContent(json, null, "application/json"), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_lists_assets_ordered_by_ticker()
    {
        await _client.PostAsJsonAsync("/assets", new { ticker = "MXRF11", type = "Fii" }, Ct);
        await _client.PostAsJsonAsync("/assets", new { ticker = "BOVA11", type = "Etf" }, Ct);

        var response = await _client.GetAsync("/assets", Ct);
        var tickers = (await ReadJsonAsync(response)).EnumerateArray()
            .Select(asset => asset.GetProperty("ticker").GetString()!)
            .ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("MXRF11", tickers);
        Assert.Contains("BOVA11", tickers);
        Assert.Equal(tickers.Order(StringComparer.Ordinal), tickers);
    }

    [Fact]
    public async Task Get_returns_404_for_an_asset_that_does_not_exist()
    {
        var response = await _client.GetAsync("/assets/999999", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private static async Task AssertValidationErrorAsync(HttpResponseMessage response, string field)
    {
        var body = await ReadJsonAsync(response);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(body.GetProperty("errors").TryGetProperty(field, out _), $"errors deveria conter '{field}'.");
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
}
