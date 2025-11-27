namespace DenemeProjesiHandMade.Models.CategoryClass;

public class CategoryImage : EntityBase
{
    public Category Category { get; set; }
    public long CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
}
