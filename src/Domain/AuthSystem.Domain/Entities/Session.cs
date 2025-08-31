using AuthSystem.Domain.Common;

namespace AuthSystem.Domain.Entities;

public class Session : BaseEntity
{
    public Guid UserId { get; private set; }
    public string JwtToken { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }

    public Session(Guid userId, string jwtToken, DateTime expiresAt)
    {
        UserId = userId;
        JwtToken = jwtToken;
        ExpiresAt = expiresAt;
        IsRevoked = false;
    }

    public void Revoke() => IsRevoked = true;
}
