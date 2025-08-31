using AuthSystem.Domain.Entities;

public interface ITokenService
{
    string GenerateJwt(User user);
    RefreshToken GenerateRefreshToken(Guid userId);
}
