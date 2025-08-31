using AuthSystem.Application.Interfaces;
using AuthSystem.Domain.Entities;
using AuthSystem.Domain.Interfaces;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepo;

    public SessionService(ISessionRepository sessionRepo)
    {
        _sessionRepo = sessionRepo;
    }

    public async Task CreateSessionAsync(Guid userId, string jwtToken, DateTime expiresAt)
    {
        var session = new Session(userId, jwtToken, expiresAt);
        await _sessionRepo.AddAsync(session);
    }

    public async Task<bool> IsTokenValidAsync(string jwtToken)
    {
        var session = await _sessionRepo.GetByTokenAsync(jwtToken);
        return session != null && !session.IsRevoked && session.ExpiresAt > DateTime.UtcNow;
    }

    public async Task RevokeSessionAsync(string jwtToken)
    {
        var session = await _sessionRepo.GetByTokenAsync(jwtToken);
        if (session != null)
            session.Revoke();
    }
}
