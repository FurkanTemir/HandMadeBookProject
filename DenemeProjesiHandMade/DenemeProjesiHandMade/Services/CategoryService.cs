using Deneme.Models.CategoryViewModels;
using DenemeProjesiHandMade.Context;
using DenemeProjesiHandMade.Interfaces;
using DenemeProjesiHandMade.Models.CategoryClass;
using DenemeProjesiHandMade.Models.CategoryViewModels;
using Microsoft.EntityFrameworkCore;

namespace DenemeProjesiHandMade.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Error)> AddCategoryAsync(CategoryAddViewModel model)
    {
        var category = new Category
        {
            Name = model.CategoryName
        };

        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        return (true, null);
    }

    public Task<(bool Success, string Error)> DeleteCategoryAsync(long id)
    {
        throw new NotImplementedException();
    }

    public async Task<ICollection<CategoryGetViewModel>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .Select(c => new CategoryGetViewModel
            {
                Id = c.Id,
                CategoryName = c.Name,
            })
            .ToListAsync();
    }
}
