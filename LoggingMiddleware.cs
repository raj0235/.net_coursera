namespace UserManagementAPI.Middleware;

/// <summary>
/// Logging Middleware — Activity 3, Step 2.
///
/// Logs every HTTP request and response including:
///   - Timestamp
///   - HTTP method
///   - Request path and query string
///   - Response status code
///   - Elapsed time in milliseconds
///   - Client IP address
///
/// Copilot prompt used:
///   "Generate middleware to log HTTP requests and responses in ASP.NET Core."
///
/// Copilot also suggested:
///   - Using Stopwatch instead of DateTime subtraction for more accurate timing.
///   - Wrapping the next(context) call so we capture the status code AFTER
///     the response is written (not before).
/// </summary>
public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var request   = context.Request;
        var clientIp  = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Log the incoming request BEFORE passing it down the pipeline
        _logger.LogInformation(
            "[REQUEST]  {Method} {Path}{Query} — IP: {IP} — {Timestamp}",
            request.Method,
            request.Path,
            request.QueryString,
            clientIp,
            DateTime.UtcNow.ToString("o"));

        // Pass control to the next middleware in the pipeline
        await _next(context);

        stopwatch.Stop();

        // Log the outgoing response AFTER the controller has written it
        _logger.LogInformation(
            "[RESPONSE] {Method} {Path} — {StatusCode} — {Elapsed}ms",
            request.Method,
            request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
}

// Extension method for clean registration in Program.cs
public static class LoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app) =>
        app.UseMiddleware<LoggingMiddleware>();
}
