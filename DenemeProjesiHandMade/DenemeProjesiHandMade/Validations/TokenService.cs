
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DenemeProjesiHandMade.Validations;

public class TokenService : ITokenService
{
    private static readonly ConcurrentDictionary<string, bool> RevokedTokens = new();
    private readonly IConfiguration _config;
    private readonly ILogger<TokenService> _logger;

    public TokenService(IConfiguration config, ILogger<TokenService> logger)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool IsTokenRevoked(string token)
    {
        return !string.IsNullOrWhiteSpace(token) &&
               RevokedTokens.ContainsKey(token);
    }

    public void RevokeToken(string token)
    {
        if (!string.IsNullOrWhiteSpace(token))
        {
            RevokedTokens[token] = true;
        }
    }

    public async Task<(long? userId, string? userName, string? userEmail, List<string>? roles)> ValidateTokenAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            _logger.LogWarning("Empty token provided");
            return (null, null, null, null);
        }

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]!);

            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _config["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out var validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            // Long parse işlemi
            var userIdClaim = jwtToken.Claims.FirstOrDefault(x =>
                x.Type == ClaimTypes.NameIdentifier ||
                x.Type == JwtRegisteredClaimNames.Sub)?.Value;

            if (!long.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                _logger.LogError($"Invalid User ID format: {userIdClaim}");
                return (null, null, null, null);
            }

            var userName = jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value;
            var userEmail = jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value;

            // Rolleri çıkar
            var roles = jwtToken.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            return (userId, userName, userEmail, roles);
        }
        catch (SecurityTokenExpiredException)
        {
            _logger.LogWarning("Expired token");
            return (null, null, null, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token validation failed");
            return (null, null, null, null);
        }
    }
}