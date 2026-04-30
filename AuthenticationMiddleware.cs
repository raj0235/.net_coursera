namespace UserManagementAPI.Middleware;

/// <summary>
/// Authentication Middleware — Activity 3, Step 4.
///
/// Validates a Bearer token from the Authorization header on every /api/* request.
/// Returns 401 Unauthorized for missing or invalid tokens.
/// Public routes (/health, /swagger) bypass authentication.
///
/// In production, replace the hardcoded token list with JWT validation
/// (Microsoft.AspNetCore.Authentication.JwtBearer).
///
/// Copilot was used to:
///   - Scaffold the token-extraction logic (splitting "Bearer <token>").
///   - Suggest the PublicPaths whitelist pattern to avoid protecting
///     health-check and Swagger endpoints.
///   - Recommend returning WWW-Authenticate header on 401 per RFC 6750.
/// </summary>
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    // Hardcoded valid tokens — replace with a real token store or JWT in production
    private static readonly HashSet<string> _validTokens = new(StringComparer.Ordinal)
    {
        "token-admin-abc123",
        "token-user-xyz456",
        "token-test-999",
    };

    // Paths that bypass authentication (Swagger UI, health check)
    private static readonly HashSet<string> _publicPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/swagger",
        "/swagger/index.html",
    };

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Allow public routes and Swagger assets through without a token
        bool isPublic = _publicPaths.Any(p =>
            path.Equals(p, StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase));

        if (isPublic)
        {
            await _next(context);
            return;
        }

        // Only enforce auth on /api/* paths
        if (!path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Extract the Bearer token from the Authorization header
        string? authHeader = context.Request.Headers["Authorization"];

        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Auth: missing or malformed Authorization header on {Path}", path);
            await WriteUnauthorized(context, "Authorization header is missing or malformed. Use: Bearer <token>");
            return;
        }

        var token = authHeader["Bearer ".Length..].Trim();

        if (!_validTokens.Contains(token))
        {
            _logger.LogWarning("Auth: invalid token on {Path}", path);
            await WriteUnauthorized(context, "Invalid token.");
            return;
        }

        // Token is valid — continue
        _logger.LogDebug("Auth: token accepted on {Path}", path);
        await _next(context);
    }

    private static async Task WriteUnauthorized(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        // RFC 6750 requires this header on 401 for Bearer auth
        context.Response.Headers["WWW-Authenticate"] = "Bearer";
        context.Response.ContentType = "application/json";

        var body = $"{{\"error\":\"Unauthorized\",\"message\":\"{message}\"}}";
        await context.Response.WriteAsync(body);
    }
}

public static class AuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder app) =>
        app.UseMiddleware<AuthenticationMiddleware>();
}
