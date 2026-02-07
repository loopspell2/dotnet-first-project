// Middleware/JwtMiddleware.cs
public class JwtMiddleware
{
    private readonly RequestDelegate _next;

    public JwtMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, IJwtService jwtService, ApplicationDbContext dbContext)
    {
        // 1. Extract token from Authorization header
        var token = context.Request.Headers["Authorization"]
            .FirstOrDefault()?.Split(" ").Last();

        // 2. Validate token and attach user to context
        if (token != null)
        {
            var userId = jwtService.ValidateToken(token);
            
            if (userId != null)
            {
                // Attach user to context for use in controllers
                context.Items["User"] = await dbContext.Users
                    .FirstOrDefaultAsync(u => u.Id == userId.Value);
            }
        }

        await _next(context);
    }
}