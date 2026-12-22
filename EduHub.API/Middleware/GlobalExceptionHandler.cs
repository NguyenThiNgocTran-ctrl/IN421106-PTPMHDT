using System.ComponentModel.DataAnnotations;
using EduHub.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Middleware;

/// <summary>Đổi ngoại lệ chưa bắt thành ProblemDetails (RFC 9457) với status code phù hợp.</summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title, detail) = ex switch
        {
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found", ex.Message),
            ValidationException or ArgumentException => (StatusCodes.Status400BadRequest, "Bad Request", ex.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden", ex.Message),
            DomainException or InvalidOperationException => (StatusCodes.Status409Conflict, "Conflict", ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

        ctx.Response.StatusCode = status;
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = ctx.Request.Path
        };

        await ctx.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", ct);
        return true;
    }
}