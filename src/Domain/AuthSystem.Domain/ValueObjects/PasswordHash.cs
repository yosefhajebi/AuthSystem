using AuthSystem.Domain.Exceptions;

namespace AuthSystem.Domain.ValueObjects;

public class PasswordHash
{
    public string Value { get; private set; }

    public PasswordHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new DomainException("Password hash cannot be empty");
        Value = hash;
    }
}
