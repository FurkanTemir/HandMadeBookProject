namespace DenemeProjesiHandMade.Models.CategoryClass;

public class Category : EntityBase
{
    public string? Name { get; set; }
    public string? LongDescription { get; set; }
    public string? ShortDescription { get; set; }
    public ICollection<CategoryImage> CategoryImages { get; set; } = new List<CategoryImage>();
    public ICollection<BookCategory>? BookCategories { get; set; } = new List<BookCategory>();
}
