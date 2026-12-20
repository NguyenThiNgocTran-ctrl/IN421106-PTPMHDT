using EduHub.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Middleware;

// Xử lý lỗi toàn cục: mọi exception chưa bắt đều đi qua đây và trở thành ProblemDetails (RFC 9457).
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Bad Request"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(ex, "Unhandled exception at {Method} {Path}", ctx.Request.Method, ctx.Request.Path);
        }
        else
        {
            logger.LogWarning("Handled {ExceptionType} ({Status}) at {Method} {Path}: {Message}",
                ex.GetType().Name, status, ctx.Request.Method, ctx.Request.Path, ex.Message);
        }

        var detail = status == StatusCodes.Status500InternalServerError && !env.IsDevelopment()
            ? "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau."
            : ex.Message;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = ctx.Request.Path
        };
        problem.Extensions["traceId"] = ctx.TraceIdentifier;

        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";
        await ctx.Response.WriteAsJsonAsync(problem, cancellationToken: ct);
        return true;
    }
}