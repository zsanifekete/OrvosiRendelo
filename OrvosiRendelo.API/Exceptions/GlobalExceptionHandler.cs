using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace OrvosiRendelo.API.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            PatientNotFoundException =>
                (
                    StatusCodes.Status404NotFound,
                    "Beteg nem található",
                    exception.Message
                ),

            PatientAlreadyExistsException =>
                (
                    StatusCodes.Status409Conflict,
                    "A beteg már létezik",
                    exception.Message
                ),

            PatientHasExaminationsException =>
                (
                    StatusCodes.Status409Conflict,
                    "A beteg nem törölhető",
                    exception.Message
                ),

            _ =>
                (
                    StatusCodes.Status500InternalServerError,
                    "Belső szerverhiba",
                    "Váratlan hiba történt a kérés feldolgozása során."
                )
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}