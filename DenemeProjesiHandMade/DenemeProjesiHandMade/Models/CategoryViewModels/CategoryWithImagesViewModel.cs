using DenemeProjesiHandMade.Models;
using DenemeProjesiHandMade.Models.CategoryClass;

namespace Deneme.Models.CategoryViewModels;

public class CategoryWithImagesViewModel
{
    public CategoryGetViewModel Category { get; set; }
    public int CategoryId { get; set; } 
    public List<CategoryImage> Images { get; set; }
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    public List<Comment> Comments { get; set; }
    public Comment NewComment { get; set; }
    public int UserId { get; set; }
    public int TotalCommentCount { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasNextPage => CurrentPage * PageSize < TotalCommentCount;
}
