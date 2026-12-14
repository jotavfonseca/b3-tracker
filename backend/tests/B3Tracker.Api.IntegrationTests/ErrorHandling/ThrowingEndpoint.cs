using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace B3Tracker.Api.IntegrationTests.ErrorHandling;

/// <summary>
/// Api sem banco com um endpoint de teste que lança a exceção pedida, para exercitar o tratamento de erros.
/// </summary>
internal static class ThrowingEndpoint
{
    public const string Path = "/__tests/throw";

    public static WebApplicationFactory<Program> CreateApi(Func<HttpContext, Exception> exceptionFor) =>
        // O banco não é usado nestes testes.
        new ApiFactory("Host=localhost;Port=1;Database=none;Username=none;Password=none")
            .WithWebHostBuilder(builder => builder.ConfigureServices(services =>
                services.AddSingleton<IStartupFilter>(new Filter(exceptionFor))));

    // Entra no fim do pipeline da Api, depois do UseExceptionHandler, para que a exceção passe por ele.
    private sealed class Filter(Func<HttpContext, Exception> exceptionFor) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Use((HttpContext context, RequestDelegate nextMiddleware) =>
                context.Request.Path == Path ? throw exceptionFor(context) : nextMiddleware(context));
        };
    }
}
