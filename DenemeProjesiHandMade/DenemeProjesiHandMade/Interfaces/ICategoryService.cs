using Deneme.Models.CategoryViewModels;
using DenemeProjesiHandMade.Models.CategoryViewModels;

namespace DenemeProjesiHandMade.Interfaces;

public interface ICategoryService
{
    Task<ICollection<CategoryGetViewModel>> GetAllCategoriesAsync();
    Task<(bool Success, string Error)> AddCategoryAsync(CategoryAddViewModel model);
    Task<(bool Success, string Error)> DeleteCategoryAsync(long id);
}
