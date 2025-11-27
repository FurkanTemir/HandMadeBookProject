using System.ComponentModel.DataAnnotations;


namespace DenemeProjesiHandMade.Models.UserViewModels;
public class UpdateProfileViewModel
{
    [Required(ErrorMessage = "Ad alanı zorunludur")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Soyad alanı zorunludur")]
    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "Email alanı zorunludur")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi girin")]
    public string Email { get; set; }

    public string ProfilePicture { get; set; }

    [Display(Name = "Profil Resmi")]
    [DataType(DataType.Upload)]
    public IFormFile ProfilePictureFile { get; set; }
}