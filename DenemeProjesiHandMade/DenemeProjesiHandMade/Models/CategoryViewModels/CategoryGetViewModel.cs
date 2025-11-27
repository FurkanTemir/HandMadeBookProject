using DenemeProjesiHandMade.Models.CategoryClass;

namespace Deneme.Models.CategoryViewModels;

public class CategoryGetViewModel
{
    public long Id { get; set; }
    public string? CategoryName { get; set; }
    public ICollection<CategoryImage> CategoryImages { get; set; } = new List<CategoryImage>();
}
