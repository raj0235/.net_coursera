using System.Text.Json;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Error Handling Middleware — Activity 3, Step 3.
///
/// Catches any unhandled exception that bubbles up from downstream middleware
/// or controllers and returns a consistent JSON error response so clients always
/// receive a well-formed body even on unexpected failures.
///
/// Must be registered FIRST in the pipeline (Program.cs) so it wraps everything else.
///
/// Copilot was used to:
///   - Suggest catching Exception at the top level and logging with LogError.
///   - Recommend resetting context.Response before writing to avoid
///     "headers already sent" exceptions.
///   - Generate the JSON serialization options for camelCase output.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next   = next;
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
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", 
                context.Request.Method, context.Request.Path);

            await WriteErrorResponse(context, ex);
        }
    }

    private static async Task WriteErrorResponse(HttpContext context, Exception ex)
    {
        // Clear any partial response that may have been written
        context.Response.Clear();
        context.Response.StatusCode  = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var errorResponse = new
        {
            error     = "Internal server error.",
            message   = ex.Message,           // remove in production if you don't want to leak details
            timestamp = DateTime.UtcNow.ToString("o"),
        };

        var json = JsonSerializer.Serialize(errorResponse, _jsonOptions);
        await context.Response.WriteAsync(json);
    }
}

public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalErrorHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ErrorHandlingMiddleware>();
}
