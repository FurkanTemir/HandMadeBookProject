using System.ComponentModel.DataAnnotations;

namespace DenemeProjesiHandMade.Models.UserViewModels;
public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; }
}