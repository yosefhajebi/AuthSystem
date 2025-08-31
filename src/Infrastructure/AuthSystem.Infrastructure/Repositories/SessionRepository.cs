public class SessionRepository : ISessionRepository
{
    private readonly AppDbContext _db;
    public SessionRepository(AppDbContext db) => _db = db;

    public async Task<Session?> GetByTokenAsync(string token) =>
        await _db.Sessions.FirstOrDefaultAsync(s => s.JwtToken == token);

    public async Task AddAsync(Session session)
    {
        await _db.Sessions.AddAsync(session);
        await _db.SaveChangesAsync();
    }

    public void Revoke(Session session)
    {
        session.Revoke();
        _db.Sessions.Update(session);
        _db.SaveChanges();
    }
}
