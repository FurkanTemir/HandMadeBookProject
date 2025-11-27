using DenemeProjesiHandMade.Models.UserViewModels;

namespace DenemeProjesiHandMade.Interfaces
{
    public interface IUserService
    {
        Task<(bool Success, string Error)> RegisterUserAsync(UserRegisterViewModel model);
        Task<(bool Success, string Error, string Token)> LoginUserAsync(LoginViewModel model);
    }
}
