using DenemeProjesiHandMade.Models.CategoryClass;

namespace DenemeProjesiHandMade.Models;

public class Comment : EntityBase
{
    public string Content { get; set; }
    public long BookId { get; set; }
    public Book Book { get; set; }
    public long UserId { get; set; }
    public User User { get; set; }
}