namespace DenemeProjesiHandMade.Models;

public class BookRating
{
    public int Id { get; set; }
    public int RatingValue{ get; set; } // 1-5 arası bir değer
    public DateTime RatingDate { get; set; } = DateTime.Now;
    public long BookId { get; set; }
    public  virtual Book Book { get; set; }
    public long UserId { get; set; }
    public  virtual User User { get; set; }
    public string? Comment { get; set; }
}