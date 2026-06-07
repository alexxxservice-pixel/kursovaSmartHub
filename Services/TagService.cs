using SmartHub.Data;
using SmartHub.Models;

namespace SmartHub.Services;

public class TagService : ITagService
{
    private readonly JsonDatabase _db;

    public TagService(JsonDatabase db) => _db = db;

    public Task<List<Tag>> GetAllAsync()
        => Task.FromResult(_db.Tags.OrderBy(t => t.Name).ToList());

    public async Task CreateAsync(Tag tag)
    {
        tag.Id = _db.NextTagId();
        _db.Tags.Add(tag);
        await _db.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var tag = _db.Tags.FirstOrDefault(t => t.Id == id);
        if (tag is null) return;

        // Знімаємо тег з усіх нотаток (нотатки НЕ видаляємо)
        foreach (var task in _db.Tasks.Where(t => t.TagIds.Contains(id)))
        {
            task.TagIds.Remove(id);
            var toRemove = task.Tags.FirstOrDefault(t => t.Id == id);
            if (toRemove is not null)
                ((List<Tag>)task.Tags).Remove(toRemove);
        }

        _db.Tags.Remove(tag);
        await _db.SaveAsync();
    }
}
