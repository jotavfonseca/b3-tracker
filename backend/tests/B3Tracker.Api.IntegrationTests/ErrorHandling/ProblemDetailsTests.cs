using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace B3Tracker.Api.IntegrationTests.ErrorHandling;

[Trait("Category", "Integration")]
public sealed class ProblemDetailsTests
{
    private const string ThrowPath = "/__tests/throw";
    private const string SecretMessage = "detalhe interno que não pode vazar";

    [Fact]
    public async Task Unhandled_exception_returns_500_problem_details_without_internal_details()
    {
        // O banco não é usado neste teste.
        await using var api = new ApiFactory("Host=localhost;Port=1;Database=none;Username=none;Password=none")
            .WithWebHostBuilder(builder => builder.ConfigureServices(services =>
                services.AddSingleton<IStartupFilter, ThrowingEndpointFilter>()));
        var client = api.CreateClient();

        var response = await client.GetAsync(ThrowPath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain(SecretMessage, body);
        Assert.DoesNotContain(nameof(InvalidOperationException), body);
    }

    // Entra no fim do pipeline da Api, depois do UseExceptionHandler, para que a exceção passe por ele.
    private sealed class ThrowingEndpointFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Use((HttpContext context, RequestDelegate nextMiddleware) =>
                context.Request.Path == ThrowPath
                    ? throw new InvalidOperationException(SecretMessage)
                    : nextMiddleware(context));
        };
    }
}
