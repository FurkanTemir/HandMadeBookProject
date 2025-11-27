namespace DenemeProjesiHandMade.Validations;

public interface ITokenService
{
    Task<(long? userId, string? userName, string? userEmail, List<string>? roles)> ValidateTokenAsync(string token);
    void RevokeToken(string token);
    bool IsTokenRevoked(string token);
}
