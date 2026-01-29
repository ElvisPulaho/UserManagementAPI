namespace UserManagementAPI.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var authHeader = context.Request.Headers["Authorization"].ToString();

        // Check if Authorization header exists and starts with Bearer
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: Missing or invalid token." });
            return;
        }

        // Extract token
        var token = authHeader.Replace("Bearer ", "").Trim();

        // Validate token (replace with real JWT or API key validation)
        if (!IsTokenValid(token))
        {
            _logger.LogWarning("Unauthorized request with invalid token");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: Invalid token." });
            return;
        }

        // Token is valid → continue pipeline
        await _next(context);
    }

    private bool IsTokenValid(string token)
    {
        // Placeholder logic — replace with real validation
        return token == "my-secret-token";
    }
}
