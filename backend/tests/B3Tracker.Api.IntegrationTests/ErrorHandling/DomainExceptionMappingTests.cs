using System.Net;
using B3Tracker.Application.Common;
using B3Tracker.Domain.Common;

namespace B3Tracker.Api.IntegrationTests.ErrorHandling;

[Trait("Category", "Integration")]
public sealed class DomainExceptionMappingTests
{
    // Nenhum endpoint do assets lança BusinessRuleException, então o 422 é exercitado pelo endpoint de teste.
    [Theory]
    [InlineData("validation", HttpStatusCode.BadRequest)]
    [InlineData("business-rule", HttpStatusCode.UnprocessableEntity)]
    [InlineData("conflict", HttpStatusCode.Conflict)]
    [InlineData("not-found", HttpStatusCode.NotFound)]
    public async Task Known_exceptions_become_problem_details_with_their_status(string kind, HttpStatusCode expected)
    {
        await using var api = ThrowingEndpoint.CreateApi(_ => ExceptionFor(kind));
        var client = api.CreateClient();

        var response = await client.GetAsync(ThrowingEndpoint.Path, TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private static Exception ExceptionFor(string kind) => kind switch
    {
        "validation" => new DomainValidationException("ticker", "inválido"),
        "business-rule" => new BusinessRuleException("regra violada"),
        "conflict" => new ConflictException("já existe"),
        "not-found" => new NotFoundException("não encontrado"),
        _ => new ArgumentOutOfRangeException(nameof(kind)),
    };
}
