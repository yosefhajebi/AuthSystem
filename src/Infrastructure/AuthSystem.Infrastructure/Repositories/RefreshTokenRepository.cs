public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _db;
    public RefreshTokenRepository(AppDbContext db) => _db = db;

    public async Task<RefreshToken?> GetByTokenAsync(string token) =>
        await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);

    public async Task AddAsync(RefreshToken token)
    {
        await _db.RefreshTokens.AddAsync(token);
        await _db.SaveChangesAsync();
    }

    public void MarkAsUsed(RefreshToken token)
    {
        token.MarkAsUsed();
        _db.RefreshTokens.Update(token);
        _db.SaveChanges();
    }

    public void Revoke(RefreshToken token)
    {
        token.Revoke();
        _db.RefreshTokens.Update(token);
        _db.SaveChanges();
    }
}
