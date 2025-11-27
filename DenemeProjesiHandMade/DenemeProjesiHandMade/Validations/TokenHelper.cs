using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DenemeProjesiHandMade.Validations;

public static class TokenHelper
{
    public static string GenerateToken(User user, IConfiguration config)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));
        if (user.Id <= 0) throw new ArgumentException("User ID must be greater than 0");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            config["Jwt:Key"] ?? throw new ArgumentException("JWT Key not configured")));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.Name, user.FirstName ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        if (user.Roles != null)
        {
            foreach (var role in user.Roles.Where(r => r.Role?.Name != null))
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Role.Name!));
            }
        }

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}