using AuthSystem.Domain.ValueObjects;
using AuthSystem.Domain.Common;

namespace AuthSystem.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; private set; }
    public Email Email { get; private set; }
    public PasswordHash PasswordHash { get; private set; }
    public List<Role> Roles { get; private set; } = new();

    public User(string username, Email email, PasswordHash passwordHash)
    {
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
    }

    public bool HasRole(string roleName) =>
        Roles.Any(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));

    public void AddRole(Role role)
    {
        if (!HasRole(role.Name))
            Roles.Add(role);
    }
}
