using Microsoft.AspNetCore.DataProtection;

public class TokenEncryptor
{
    private readonly IDataProtector _protector;

    public TokenEncryptor(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("TokenEncryptionPurpose");
    }

    public string Encrypt(string token)
    {
        return _protector.Protect(token);
    }

    public string Decrypt(string encryptedToken)
    {
        try
        {
            return _protector.Unprotect(encryptedToken);
        }
        catch
        {
            throw new InvalidOperationException("توکن نامعتبر یا خراب است.");
        }
    }
}
