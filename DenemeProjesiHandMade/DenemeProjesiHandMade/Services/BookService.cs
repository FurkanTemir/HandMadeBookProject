using DenemeProjesiHandMade.Context;
using DenemeProjesiHandMade.Interfaces;
using DenemeProjesiHandMade.Models;
using DenemeProjesiHandMade.Models.BookViewModels;
using Microsoft.EntityFrameworkCore;

namespace DenemeProjesiHandMade.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _context;

    public BookService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Error)> AddBookAsync(AddBookViewModel model)
    {
        var book = new Book
        {
            Title = model.Title,
            Author = model.Author,
            LongDescription = model.LongDescription,
            ShortDescription = model.ShortDescription,
            IsActive = model.IsActive
        };

        foreach (var categoryId in model.CategoryIds)
        {
            if(!await _context.Categories.AnyAsync(c => c.Id == categoryId))
            {
                return (false, $"Category with ID {categoryId} does not exist.");
            }

            book.BookCategories.Add(new BookCategory
            {
                Book = book,
                CategoryId = categoryId
            });
        }

        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();

        return (true, null);    
    }

    public async Task<List<BookViewModel>> GetBooksByCategoryAsync(long categoryId)
    {
        return await _context.Books
            .Where(b => b.BookCategories.Any(bc => bc.CategoryId == categoryId))
            .Select(b => new BookViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author
            })
            .ToListAsync();
    }
}
