using Microsoft.AspNetCore.Mvc;
using SmartHub.Models;
using SmartHub.Services;

namespace SmartHub.Controllers;

public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
        => _categoryService = categoryService;

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync();
        return View(categories);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string name, string colorHex)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            await _categoryService.CreateAsync(new Category
            {
                Name = name.Trim(),
                ColorHex = string.IsNullOrWhiteSpace(colorHex) ? "#6c757d" : colorHex
            });
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
