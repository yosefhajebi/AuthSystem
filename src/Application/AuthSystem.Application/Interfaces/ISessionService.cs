public interface ISessionService
{
    Task CreateSessionAsync(Guid userId, string jwtToken, DateTime expiresAt);
    Task<bool> IsTokenValidAsync(string jwtToken);
    Task RevokeSessionAsync(string jwtToken);
}
