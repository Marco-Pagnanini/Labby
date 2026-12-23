using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Menu.Controller;

/// <summary>
/// Trasforma gli errori dei validator in una risposta 400 con i messaggi divisi per campo.
/// </summary>
public class ValidationExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validation)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ValidationProblemDetails(new ValidationResult(validation.Errors).ToDictionary())
            {
                Title = "Dati non validi",
                Status = StatusCodes.Status400BadRequest
            }
        });
    }
}
