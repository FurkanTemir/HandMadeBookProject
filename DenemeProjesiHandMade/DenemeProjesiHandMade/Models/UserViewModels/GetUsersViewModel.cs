using DenemeProjesiHandMade.Models.UserClass;

namespace DenemeProjesiHandMade.Models.UserViewModels;

public class GetUsersViewModel
{
    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? ProfilePicture { get; set; }
    public List<UserRole>? Roles { get; set; } = new List<UserRole>();
    public bool IsActive { get; set; } = true;
    public bool IsEmailVerified { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
