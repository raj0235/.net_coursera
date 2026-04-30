using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

// ─── Builder ──────────────────────────────────────────────────────────────────
var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();

// Register UserService as a singleton so the in-memory store persists across requests.
// Swap this for a scoped DbContext registration when you add a real database.
builder.Services.AddSingleton<IUserService, UserService>();

// Swagger / OpenAPI — makes all endpoints testable in the browser at /swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "UserManagementAPI",
        Version     = "v1",
        Description = "TechHive Solutions — User Management REST API.\n\n" +
                      "**Authentication:** include a Bearer token in the Authorization header.\n\n" +
                      "Valid test tokens: `token-admin-abc123`, `token-user-xyz456`, `token-test-999`",
    });

    // Adds the Authorize button to the Swagger UI
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "Token",
        In           = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description  = "Enter your token. Example: token-admin-abc123",
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id   = "Bearer",
                }
            },
            Array.Empty<string>()
        }
    });
});

// ─── App ──────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Middleware Pipeline ──────────────────────────────────────────────────────
//
// Activity 3, Step 5 — Correct middleware order (per Copilot's recommendation):
//
//   1. ErrorHandlingMiddleware  — FIRST, so it wraps everything and catches all exceptions
//   2. AuthenticationMiddleware — SECOND, so unauthenticated requests are rejected early
//   3. LoggingMiddleware        — THIRD, after auth so we only log legitimate traffic
//
// Copilot explained: error handling must be outermost so it can catch exceptions
// thrown by authentication or logging. Authentication comes before logging because
// there's no value in logging requests that will be rejected anyway.
// ─────────────────────────────────────────────────────────────────────────────
app.UseGlobalErrorHandling();     // 1. Error handling — catches everything below
app.UseTokenAuthentication();     // 2. Auth — gate all /api/* routes
app.UseRequestLogging();          // 3. Logging — records every passing request

// Swagger UI (available in all environments for demo purposes)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "UserManagementAPI v1");
    c.RoutePrefix = "swagger";
});

// Health check endpoint — no auth required
app.MapGet("/health", () => Results.Ok(new { status = "OK", timestamp = DateTime.UtcNow }));

app.MapControllers();

// ─── Start ────────────────────────────────────────────────────────────────────
Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
Console.WriteLine("║       UserManagementAPI — TechHive Solutions     ║");
Console.WriteLine("╠══════════════════════════════════════════════════╣");
Console.WriteLine("║  Swagger UI: http://localhost:5000/swagger        ║");
Console.WriteLine("║  Health:     http://localhost:5000/health         ║");
Console.WriteLine("║                                                   ║");
Console.WriteLine("║  Test tokens:                                     ║");
Console.WriteLine("║    token-admin-abc123                             ║");
Console.WriteLine("║    token-user-xyz456                              ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

app.Run();
