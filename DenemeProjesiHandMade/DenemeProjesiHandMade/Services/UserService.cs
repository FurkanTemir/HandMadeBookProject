using DenemeProjesiHandMade.Context;
using DenemeProjesiHandMade.Interfaces;
using DenemeProjesiHandMade.Models.UserClass;
using DenemeProjesiHandMade.Models.UserViewModels;
using DenemeProjesiHandMade.Validations;
using Microsoft.EntityFrameworkCore;

namespace DenemeProjesiHandMade.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<UserService> _logger;

    public UserService(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, ILogger<UserService> logger)
    {
        _context = context;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<(bool Success, string Error, string Token)> LoginUserAsync(LoginViewModel model)
    {
        try
        {
            var normalizedEmail = model.Email.Trim().ToLower();
            var user = await _context.Users
                .Include(u => u.Security)
                .Include(u => u.Roles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail);

            if (user?.Security == null)
            {
                return (false, "Kullanıcı bulunamadi", null);
            }

            if (!user.IsActive)
            {
                return (false, "Hesabınız aktif değil", null);
            }

            if (!HashHelper.VerifyPassword(model.Password, user.Security.PasswordHash, user.Security.Salt))
            {
                return (false, "Geçersiz kullanıcı adı veya şifre", null);
            }

            var token = TokenHelper.GenerateToken(user, _configuration);

            _httpContextAccessor.HttpContext?.Response.Cookies.Append("jwt", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return (true, null, token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return (false, "Giriş işlemi sırasında bir hata oluştu", null);
        }
    }

    public async Task<(bool Success, string Error)> RegisterUserAsync(UserRegisterViewModel model)
    {
        var (passwordHash, salt) = HashHelper.CreatePasswordHash(model.Password);

        var user = new User
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            IsActive = true,
            IsEmailVerified = false,
            EmailVerificationToken = Guid.NewGuid().ToString("N")
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var userSecurity = new UserSecurity
        {
            UserId = user.Id,
            PasswordHash = passwordHash,
            Salt = salt
        };
        await _context.UserSecurities.AddAsync(userSecurity);
        await _context.SaveChangesAsync();

        return (true, null);
    }
}
