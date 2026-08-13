using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TaskBoard.Web.ErrorHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (int statusCode, string title, string detail) = exception switch
        {
            TaskConflictException => (
                StatusCodes.Status409Conflict,
                "Görev güncel değil.",
                exception.Message),
            ArgumentException => (
                StatusCodes.Status400BadRequest,
                "Doğrulama hatası.",
                exception.Message),
            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "Kayıt bulunamadı.",
                exception.Message),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Beklenmeyen bir hata oluştu.",
                "İşlem tamamlanamadı. Lütfen daha sonra tekrar deneyin.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Beklenmeyen hata. Method: {Method}, Path: {Path}, TraceId: {TraceId}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "İstek reddedildi. StatusCode: {StatusCode}, Method: {Method}, Path: {Path}, ErrorType: {ErrorType}, Message: {Message}, TraceId: {TraceId}",
                statusCode,
                httpContext.Request.Method,
                httpContext.Request.Path,
                exception.GetType().Name,
                exception.Message,
                httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        bool written = await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

        if (!written)
        {
            httpContext.Response.ContentType = "application/problem+json";
            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);
        }

        return true;
    }
}
