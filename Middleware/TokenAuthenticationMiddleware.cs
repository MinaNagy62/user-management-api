namespace UserManagementApi.Middleware;

public class TokenAuthenticationMiddleware
{
    private const string HeaderName = "X-Api-Token";
    private readonly RequestDelegate _next;
    private readonly string _expectedToken;

    public TokenAuthenticationMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _expectedToken = config["Auth:ApiToken"] ?? "dev-secret-token";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path == "/" ||
            context.Request.Path == "/health")
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var token) || token != _expectedToken)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing or invalid API token" });
            return;
        }

        await _next(context);
    }
}
