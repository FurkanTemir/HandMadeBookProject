using System.ComponentModel.DataAnnotations;

namespace DenemeProjesiHandMade.Models.UserViewModels;

public class UserAddProfileImageViewModel
{
    public long Id { get; set; }

    [Display(Name = "Profil Resmi")]
    public string? ProfilePicture { get; set; }

    [Display(Name = "Yeni Profil Resmi")]
    [DataType(DataType.Upload)]
    public IFormFile? ProfileImageFile { get; set; }
}
