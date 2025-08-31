
public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task AddAsync(RefreshToken token);
    void MarkAsUsed(RefreshToken token);
    void Revoke(RefreshToken token);
}