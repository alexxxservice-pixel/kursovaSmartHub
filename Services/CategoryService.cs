using SmartHub.Data;
using SmartHub.Models;

namespace SmartHub.Services;

public class CategoryService : ICategoryService
{
    private readonly JsonDatabase _db;

    public CategoryService(JsonDatabase db) => _db = db;

    public Task<List<Category>> GetAllAsync()
        => Task.FromResult(_db.Categories.OrderBy(c => c.Name).ToList());

    public Task<Category?> GetByIdAsync(int id)
        => Task.FromResult(_db.Categories.FirstOrDefault(c => c.Id == id));

    public async Task CreateAsync(Category category)
    {
        category.Id = _db.NextCategoryId();
        _db.Categories.Add(category);
        await _db.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var cat = _db.Categories.FirstOrDefault(c => c.Id == id);
        if (cat is null) return;

        // Знімаємо категорію з нотаток
        foreach (var task in _db.Tasks.Where(t => t.CategoryId == id))
        {
            task.CategoryId = null;
            task.Category   = null;
        }

        _db.Categories.Remove(cat);
        await _db.SaveAsync();
    }
}
