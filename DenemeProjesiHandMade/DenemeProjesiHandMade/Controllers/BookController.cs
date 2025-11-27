using DenemeProjesiHandMade.Interfaces;
using DenemeProjesiHandMade.Models.BookViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DenemeProjesiHandMade.Controllers;

public class BookController : Controller
{
    private readonly IBookService _bookService;
    private readonly ICategoryService _categoryService;

    public BookController(IBookService bookService, ICategoryService categoryService)
    {
        _bookService = bookService;
        _categoryService = categoryService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
        return View();
    }

    [HttpPost]
    public IActionResult Create(AddBookViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = _bookService.AddBookAsync(model);

        if (!result.Result.Success)
        {
            ModelState.AddModelError("", result.Result.Error);
            return View(model);
        }
        ViewBag.Categories = _categoryService.GetAllCategoriesAsync();
        return RedirectToAction("Index");
    }
}
