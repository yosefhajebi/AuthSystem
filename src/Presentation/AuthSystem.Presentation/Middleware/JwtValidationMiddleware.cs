using Microsoft.AspNetCore.Http;
using AuthSystem.Infrastructure.Auth;

public class JwtValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly JwtTokenValidator _validator;

    public JwtValidationMiddleware(RequestDelegate next, JwtTokenValidator validator)
    {
        _next = next;
        _validator = validator;
    }

    public async Task Invoke(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (!string.IsNullOrEmpty(token))
        {
            var principal = _validator.ValidateToken(token);
            if (principal != null)
                context.User = principal;
        }

        await _next(context);
    }
}
