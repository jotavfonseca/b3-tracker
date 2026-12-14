using System.Net;

namespace B3Tracker.Api.IntegrationTests.ErrorHandling;

[Trait("Category", "Integration")]
public sealed class ProblemDetailsTests
{
    private const string SecretMessage = "detalhe interno que não pode vazar";

    [Fact]
    public async Task Unhandled_exception_returns_500_problem_details_without_internal_details()
    {
        await using var api = ThrowingEndpoint.CreateApi(_ => new InvalidOperationException(SecretMessage));
        var client = api.CreateClient();

        var response = await client.GetAsync(ThrowingEndpoint.Path, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain(SecretMessage, body);
        Assert.DoesNotContain(nameof(InvalidOperationException), body);
    }
}
