using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace Api.Errors;
public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        ProblemDetails problem;
        if (exception is ValidationException validation)
            problem = new ValidationProblemDetails(validation.Errors.GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key,x => x.Select(e => e.ErrorMessage).Distinct().ToArray()))
                { Status=400, Title="One or more validation errors occurred." };
        else
        {
            logger.LogError(exception,"Unhandled request error");
            problem = new ProblemDetails { Status=500,Title="An unexpected error occurred." };
        }
        context.Response.StatusCode = problem.Status!.Value;
        if (problem is ValidationProblemDetails validationProblem)
            await context.Response.WriteAsJsonAsync(validationProblem, options: null, contentType: "application/problem+json", cancellationToken: ct);
        else
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: ct);
        return true;
    }
}
