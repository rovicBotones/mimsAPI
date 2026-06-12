using System.Net;
using System.Text.Json;

namespace mimsAPI.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                context.Request.Method, context.Request.Path);
            await WriteErrorResponse(context, ex);
        }
    }

    private static async Task WriteErrorResponse(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var isDev = context.RequestServices
            .GetRequiredService<IHostEnvironment>()
            .IsDevelopment();

        var body = JsonSerializer.Serialize(new
        {
            status = 500,
            message = "An unexpected error occurred.",
            detail = isDev ? ex.Message : null
        });

        await context.Response.WriteAsync(body);
    }
}
