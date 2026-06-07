using Microsoft.AspNetCore.Mvc;
using SmartHub.Models;
using SmartHub.Services;

namespace SmartHub.Controllers;

public class TagsController : Controller
{
    private readonly ITagService _tagService;

    public TagsController(ITagService tagService)
        => _tagService = tagService;

    public async Task<IActionResult> Index()
    {
        var tags = await _tagService.GetAllAsync();
        return View(tags);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
            await _tagService.CreateAsync(new Tag { Name = name.Trim() });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _tagService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
