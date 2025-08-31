
using AuthSystem.Application.DTOs;
using AuthSystem.Application.Interfaces;
using AuthSystem.Domain.Entities;
using AuthSystem.Domain.Interfaces;
using AuthSystem.Domain.ValueObjects;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;
    private readonly ISessionService _sessionService;
    private readonly IRefreshTokenRepository _refreshRepo;

    public AuthService(
        IUserRepository userRepo,
        ITokenService tokenService,
        ISessionService sessionService,
        IRefreshTokenRepository refreshRepo)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
        _sessionService = sessionService;
        _refreshRepo = refreshRepo;
    }

    public async Task<TokenResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = new Email(dto.Email);
        var passwordHash = new PasswordHash(Hash(dto.Password));
        var user = new User(dto.Username, email, passwordHash);
        user.AddRole(new Role("User"));

        await _userRepo.AddAsync(user);

        return await GenerateTokensAsync(user);
    }

    public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userRepo.GetByEmailAsync(dto.Email);
        if (user == null || !Verify(dto.Password, user.PasswordHash.Value))
            throw new ApplicationException("Invalid credentials");

        return await GenerateTokensAsync(user);
    }

    public async Task<TokenResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var token = await _refreshRepo.GetByTokenAsync(refreshToken);
        if (token == null || token.IsUsed || token.IsRevoked || token.ExpiresAt < DateTime.UtcNow)
            throw new ApplicationException("Invalid refresh token");

        token.MarkAsUsed();
        var user = await _userRepo.GetByIdAsync(token.UserId);
        return await GenerateTokensAsync(user!);
    }

    private async Task<TokenResponseDto> GenerateTokensAsync(User user)
    {
        var jwt = _tokenService.GenerateJwt(user);
        var refresh = _tokenService.GenerateRefreshToken(user.Id);

        await _sessionService.CreateSessionAsync(user.Id, jwt, DateTime.UtcNow.AddHours(1));
        await _refreshRepo.AddAsync(refresh);

        return new TokenResponseDto
        {
            AccessToken = jwt,
            RefreshToken = refresh.Token,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };
    }

    private string Hash(string password) => "hashed-" + password; // جایگزین با PasswordHasher
    private bool Verify(string input, string hash) => hash == "hashed-" + input;
}
