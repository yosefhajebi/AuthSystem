using AuthSystem.Domain.Entities;
using AuthSystem.Application.Interfaces;

public class TokenService : ITokenService
{
    public string GenerateJwt(User user)
    {
        // تولید JWT با اطلاعات کاربر و نقش‌ها
        return "mocked-jwt-token"; // جایگزین با JwtSecurityTokenHandler
    }

    public RefreshToken GenerateRefreshToken(Guid userId)
    {
        return new RefreshToken(userId, Guid.NewGuid().ToString(), DateTime.UtcNow.AddDays(7));
    }
}
