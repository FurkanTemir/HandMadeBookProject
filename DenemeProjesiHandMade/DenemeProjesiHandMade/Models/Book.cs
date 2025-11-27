using DenemeProjesiHandMade.Models.CategoryClass;
using System.ComponentModel.DataAnnotations.Schema;

namespace DenemeProjesiHandMade.Models;

public class Book : EntityBase
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? LongDescription { get; set; }
    public string? ShortDescription { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Comment>? Comments { get; set; } = new List<Comment>();
    public ICollection<BookCategory>? BookCategories { get; set; } = new List<BookCategory>();
    public ICollection<BookRating> Ratings { get; set; } = new List<BookRating>();
    [NotMapped]
    public double AverageRating => Ratings.Any() ? Ratings.Average(r => r.RatingValue) : 0;
}
