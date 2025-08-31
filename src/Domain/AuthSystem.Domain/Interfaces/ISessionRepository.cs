public interface ISessionRepository
{
    Task<Session?> GetByTokenAsync(string token);
    Task AddAsync(Session session);
    void Revoke(Session session);
}
