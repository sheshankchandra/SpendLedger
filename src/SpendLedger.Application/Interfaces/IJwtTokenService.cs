namespace SpendLedger.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(Guid userId, string email, string fullName);
    string GenerateRefreshToken();
}
