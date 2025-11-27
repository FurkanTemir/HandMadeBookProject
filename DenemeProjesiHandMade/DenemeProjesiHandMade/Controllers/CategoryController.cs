using DenemeProjesiHandMade.Interfaces;
using DenemeProjesiHandMade.Models.CategoryViewModels;
using DenemeProjesiHandMade.Services;
using Microsoft.AspNetCore.Mvc;

namespace DenemeProjesiHandMade.Controllers;

public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IBookService _bookService;

    public CategoryController(ICategoryService categoryService, IBookService bookService)
    {
        _categoryService = categoryService;
        _bookService = bookService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    public async Task<IActionResult> GetBooksByCategory(long categoryId)
    {
        var books = await _bookService.GetBooksByCategoryAsync(categoryId);
        return PartialView("_BooksPartial", books);
    }

    [HttpPost]
    public IActionResult Create(CategoryAddViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var result = _categoryService.AddCategoryAsync(model);
        if (!result.Result.Success)
        {
            ModelState.AddModelError("", result.Result.Error);
            return View(model);
        }
        return RedirectToAction("Index");
    }

}
