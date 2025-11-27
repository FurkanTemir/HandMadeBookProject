using System.ComponentModel.DataAnnotations;

namespace DenemeProjesiHandMade.Models.BookViewModels;

public class AddBookViewModel
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? LongDescription { get; set; }
    public string? ShortDescription { get; set; }
    public bool IsActive { get; set; } = true;
    public List<long> CategoryIds { get; set; } = new List<long>();
}
