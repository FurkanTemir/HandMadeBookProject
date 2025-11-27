using DenemeProjesiHandMade.Models;
using DenemeProjesiHandMade.Models.BookViewModels;

namespace DenemeProjesiHandMade.Interfaces;

public interface IBookService
{
    Task<(bool Success, string Error)> AddBookAsync(AddBookViewModel model);
    Task<List<BookViewModel>> GetBooksByCategoryAsync(long categoryId);
}
