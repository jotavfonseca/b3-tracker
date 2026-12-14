using System.Net;
using System.Text.Json;

namespace B3Tracker.Api.IntegrationTests.Trades;

// Os testes dividem o mesmo banco: cada um cria o próprio ativo.
[Trait("Category", "Integration")]
public sealed class TradesEndpointsTests(PostgresApiFactory factory) : IClassFixture<PostgresApiFactory>
{
    private readonly HttpClient _client = factory.Api.CreateClient();
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Post_registers_a_buy_with_201_and_it_shows_up_in_the_list()
    {
        var assetId = await CreateAssetAsync("PETR4");

        var response = await PostTradeAsync(assetId, "Buy", "2026-03-10", 100, 32.15m, 4.90m);
        var trade = await ReadJsonAsync(response);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(
            $"/assets/{assetId}/trades/{trade.GetProperty("id").GetInt32()}",
            response.Headers.Location?.OriginalString);
        var listed = Assert.Single(await ListTradesAsync(assetId));
        Assert.Equal("Buy", listed.GetProperty("type").GetString());
        Assert.Equal(32.15m, listed.GetProperty("unitPrice").GetDecimal());
    }

    [Fact]
    public async Task Post_returns_422_and_saves_nothing_when_selling_above_the_position()
    {
        var assetId = await CreateAssetAsync("VALE3");
        await PostTradeAsync(assetId, "Buy", "2026-03-10", 100, 60m);

        var response = await PostTradeAsync(assetId, "Sell", "2026-03-11", 101, 65m);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Single(await ListTradesAsync(assetId));
    }

    [Fact]
    public async Task Delete_rejects_removing_a_buy_that_covers_a_sell_and_removes_the_sell()
    {
        var assetId = await CreateAssetAsync("ITUB4");
        var buyId = await IdOfAsync(await PostTradeAsync(assetId, "Buy", "2026-03-10", 100, 30m));
        var sellId = await IdOfAsync(await PostTradeAsync(assetId, "Sell", "2026-03-11", 60, 31m));

        var rejected = await _client.DeleteAsync($"/assets/{assetId}/trades/{buyId}", Ct);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.Equal(2, (await ListTradesAsync(assetId)).Count);

        var removed = await _client.DeleteAsync($"/assets/{assetId}/trades/{sellId}", Ct);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Single(await ListTradesAsync(assetId));
    }

    [Theory]
    [InlineData("""{ "type": "Buy", "date": "2026-03-10", "quantity": 0, "unitPrice": 10 }""")]
    [InlineData("""{ "type": "Buy", "date": "2026-03-10", "quantity": 1, "unitPrice": 0 }""")]
    [InlineData("""{ "type": "Buy", "date": "2026-03-10", "quantity": 1, "unitPrice": 10, "fees": -1 }""")]
    [InlineData("""{ "type": "Short", "date": "2026-03-10", "quantity": 1, "unitPrice": 10 }""")]
    [InlineData("""{ "type": "Buy", "date": "2999-01-01", "quantity": 1, "unitPrice": 10 }""")]
    [InlineData("""{ "type": "Buy", "date": "2026-03-10", "unitPrice": 10 }""")]
    public async Task Post_rejects_invalid_values_with_400(string json)
    {
        var assetId = await CreateAssetAsync("BBAS3");

        var response = await _client.PostAsync(
            $"/assets/{assetId}/trades", new StringContent(json, null, "application/json"), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Missing_asset_or_trade_returns_404_including_a_trade_of_another_asset()
    {
        var assetId = await CreateAssetAsync("WEGE3");
        var otherAssetId = await CreateAssetAsync("ABEV3");
        var otherTradeId = await IdOfAsync(await PostTradeAsync(otherAssetId, "Buy", "2026-03-10", 1, 10m));

        Assert.Equal(HttpStatusCode.NotFound, (await PostTradeAsync(999999, "Buy", "2026-03-10", 1, 10m)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/assets/999999/trades", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync($"/assets/{assetId}/trades/999999", Ct)).StatusCode);
        Assert.Equal(
            HttpStatusCode.NotFound,
            (await _client.DeleteAsync($"/assets/{assetId}/trades/{otherTradeId}", Ct)).StatusCode);
    }

    [Fact]
    public async Task Get_lists_trades_in_chronological_order_with_buys_first_on_the_same_day()
    {
        var assetId = await CreateAssetAsync("BBDC4");
        await PostTradeAsync(assetId, "Buy", "2026-03-12", 10, 15m);
        await PostTradeAsync(assetId, "Buy", "2026-03-10", 10, 14m);
        await PostTradeAsync(assetId, "Sell", "2026-03-12", 5, 16m);
        await PostTradeAsync(assetId, "Buy", "2026-03-12", 1, 15m);

        var trades = (await ListTradesAsync(assetId))
            .Select(t => $"{t.GetProperty("date").GetString()} {t.GetProperty("type").GetString()}")
            .ToList();

        Assert.Equal(["2026-03-10 Buy", "2026-03-12 Buy", "2026-03-12 Buy", "2026-03-12 Sell"], trades);
    }

    [Fact]
    public async Task Post_rejects_a_quantity_with_more_than_6_decimals_with_400()
    {
        var assetId = await CreateAssetAsync("RENT3");

        var response = await PostTradeAsync(assetId, "Buy", "2026-03-10", 0.0000004m, 10m);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Repetir o ticker entre testes da classe devolve 409; aí reaproveita o ativo existente.
    private async Task<int> CreateAssetAsync(string ticker)
    {
        var response = await _client.PostAsJsonAsync("/assets", new { ticker, type = "Stock" }, Ct);
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            var all = await ReadJsonAsync(await _client.GetAsync("/assets", Ct));
            return all.EnumerateArray().Single(a => a.GetProperty("ticker").GetString() == ticker).GetProperty("id").GetInt32();
        }

        return await IdOfAsync(response);
    }

    private Task<HttpResponseMessage> PostTradeAsync(
        int assetId, string type, string date, decimal quantity, decimal unitPrice, decimal fees = 0) =>
        _client.PostAsJsonAsync($"/assets/{assetId}/trades", new { type, date, quantity, unitPrice, fees }, Ct);

    private async Task<List<JsonElement>> ListTradesAsync(int assetId) =>
        [.. (await ReadJsonAsync(await _client.GetAsync($"/assets/{assetId}/trades", Ct))).EnumerateArray()];

    private static async Task<int> IdOfAsync(HttpResponseMessage response) =>
        (await ReadJsonAsync(response)).GetProperty("id").GetInt32();

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
}
