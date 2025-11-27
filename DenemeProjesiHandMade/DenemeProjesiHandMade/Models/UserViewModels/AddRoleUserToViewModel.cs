using System.ComponentModel.DataAnnotations;


namespace DenemeProjesiHandMade.Models.UserViewModels;
public class AddRoleToUserViewModel
{
    public long UserId { get; set; }

    public string? RoleName { get; set; }
}