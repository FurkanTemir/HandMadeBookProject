
using DenemeProjesiHandMade.Models.UserClass;

namespace DenemeProjesiHandMade.Models.UserViewModels;

public class GetUserProfileViewModel
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string ProfilePicture { get; set; }
    public bool IsActive { get; set; }
    public bool IsEmailVerified { get; set; }
    public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
}