using B3Tracker.Application.Common;
using B3Tracker.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace B3Tracker.Api.ErrorHandling;

/// <summary>
/// Contrato de erros: exceções conhecidas viram Problem Details com o status da tabela; o resto segue para o 500 padrão.
/// </summary>
internal sealed class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        ProblemDetails? problem = exception switch
        {
            DomainValidationException e => new HttpValidationProblemDetails(
                new Dictionary<string, string[]> { [e.Field] = [e.Message] })
            { Status = StatusCodes.Status400BadRequest },
            BusinessRuleException e => new() { Status = StatusCodes.Status422UnprocessableEntity, Detail = e.Message },
            ConflictException e => new() { Status = StatusCodes.Status409Conflict, Detail = e.Message },
            NotFoundException e => new() { Status = StatusCodes.Status404NotFound, Detail = e.Message },
            // Corpo malformado em Development (fora dele o minimal API já responde 400 sem lançar).
            BadHttpRequestException e => new() { Status = e.StatusCode },
            _ => null,
        };
        if (problem is null)
        {
            return false;
        }

        context.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new()
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception,
        });
    }
}
