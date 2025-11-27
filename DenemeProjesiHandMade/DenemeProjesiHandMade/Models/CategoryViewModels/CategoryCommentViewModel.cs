using Deneme.Models.CategoryViewModels;

namespace DenemeProjesiHandMade.Models.CategoryViewModels;

public class CategoryCommentViewModel
{
    public CategoryGetViewModel Category { get; set; }
    public List<Comment> Comments { get; set; }
    public Comment NewComment { get; set; } 
}
