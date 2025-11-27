using DenemeProjesiHandMade;
using DenemeProjesiHandMade.Models;
using DenemeProjesiHandMade.Models.UserClass;

public class User : EntityBase 
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? ProfilePicture { get; set; }
    public List<UserRole> Roles { get; set; } = new List<UserRole>();
    public bool IsActive { get; set; } = true;
    public bool IsEmailVerified { get; set; } = false;
    public string? EmailVerificationToken { get; set; }
    public string? ExtraData { get; set; }
    public virtual UserSecurity? Security { get; set; }
    public ICollection<Comment>? Comments { get; set; } = new List<Comment>();
    public ICollection<BookRating> Ratings { get; set; } = new List<BookRating>();
}