using AuthSystem.Domain.Common;

namespace AuthSystem.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsUsed { get; private set; }
    public bool IsRevoked { get; private set; }

    public RefreshToken(Guid userId, string token, DateTime expiresAt)
    {
        UserId = userId;
        Token = token;
        ExpiresAt = expiresAt;
        IsUsed = false;
        IsRevoked = false;
    }

    public void MarkAsUsed() => IsUsed = true;
    public void Revoke() => IsRevoked = true;
}
