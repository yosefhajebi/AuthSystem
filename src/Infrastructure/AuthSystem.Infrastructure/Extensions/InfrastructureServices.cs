using Microsoft.Extensions.DependencyInjection;
using AuthSystem.Domain.Interfaces;

public static class InfrastructureServices
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<JwtTokenGenerator>();
        services.AddScoped<PasswordHasher>();
        return services;
    }
}
