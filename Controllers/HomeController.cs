using Microsoft.AspNetCore.Mvc;
using SmartHub.Models;
using SmartHub.Services;

namespace SmartHub.Controllers;

public class HomeController : Controller
{
    private readonly ITaskService _taskService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;

    public HomeController(ITaskService taskService, ICategoryService categoryService, ITagService tagService)
    {
        _taskService = taskService;
        _categoryService = categoryService;
        _tagService = tagService;
    }

    public async Task<IActionResult> Index(int? categoryId, int? tagId)
    {
        var tasks = await _taskService.GetAllAsync(categoryId, tagId);
        var categories = await _categoryService.GetAllAsync();
        var tags = await _tagService.GetAllAsync();

        ViewBag.Categories = categories;
        ViewBag.Tags = tags;
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.SelectedTagId = tagId;
        ViewBag.AllTags = tags; // for create modal

        return View(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string title, string? body, int? categoryId, List<int> tagIds)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            var task = new TodoTask
            {
                Title = title.Trim(),
                Body = body?.Trim(),
                CategoryId = categoryId == 0 ? null : categoryId
            };
            await _taskService.CreateAsync(task, tagIds);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleDone(int id, int? categoryId, int? tagId)
    {
        await _taskService.ToggleDoneAsync(id);
        return RedirectToAction(nameof(Index), new { categoryId, tagId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, int? categoryId, int? tagId)
    {
        await _taskService.DeleteAsync(id);
        return RedirectToAction(nameof(Index), new { categoryId, tagId });
    }
}
