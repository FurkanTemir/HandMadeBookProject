using System.Security.Cryptography;
using System.Text;

namespace DenemeProjesiHandMade.Validations;

public class HashHelper
{
    // Şifreyi hash'lemek için kullanılan fonksiyon
    public static (string passwordHash, string salt) CreatePasswordHash(string password)
    {
        using (var hmac = new HMACSHA512())
        {
            // Salt üret
            var salt = GenerateSalt();
            // Salt ile şifreyi hash'le
            hmac.Key = Encoding.UTF8.GetBytes(salt);
            var passwordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return (passwordHash, salt);
        }
    }

    // Salt üretme fonksiyonu
    private static string GenerateSalt()
    {
        using (var rng = RandomNumberGenerator.Create())  // Güncel API kullanımı
        {
            var saltBytes = new byte[16];
            rng.GetBytes(saltBytes);
            return Convert.ToBase64String(saltBytes);
        }
    }

    // Şifre doğrulama fonksiyonu
    public static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        using (var hmac = new HMACSHA512())
        {
            hmac.Key = Encoding.UTF8.GetBytes(storedSalt);
            var computedHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return computedHash == storedHash;  // Şifreyi doğrula
        }
    }
}
