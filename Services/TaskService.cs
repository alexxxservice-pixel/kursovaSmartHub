using SmartHub.Data;
using SmartHub.Models;

namespace SmartHub.Services;

public class TaskService : ITaskService
{
    private readonly JsonDatabase _db;

    public TaskService(JsonDatabase db) => _db = db;

    public Task<List<TodoTask>> GetAllAsync(int? categoryId = null, int? tagId = null)
    {
        var query = _db.Tasks.AsEnumerable();

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId);

        if (tagId.HasValue)
            query = query.Where(t => t.TagIds.Contains(tagId.Value));

        var result = query
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<TodoTask?> GetByIdAsync(int id)
        => Task.FromResult(_db.Tasks.FirstOrDefault(t => t.Id == id));

    public async Task CreateAsync(TodoTask task, List<int> tagIds)
    {
        task.Id        = _db.NextTaskId();
        task.CreatedAt = DateTime.UtcNow;
        task.TagIds    = tagIds;
        task.Category  = task.CategoryId.HasValue
            ? _db.Categories.FirstOrDefault(c => c.Id == task.CategoryId)
            : null;
        task.Tags = _db.Tags.Where(t => tagIds.Contains(t.Id)).ToList();

        _db.Tasks.Add(task);
        await _db.SaveAsync();
    }

    public async Task ToggleDoneAsync(int id)
    {
        var task = _db.Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return;
        task.IsDone = !task.IsDone;
        await _db.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = _db.Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return;
        _db.Tasks.Remove(task);
        await _db.SaveAsync();
    }
}
