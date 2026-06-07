using System.Text.Json;
using SmartHub.Models;

namespace SmartHub.Data;

/// <summary>
/// Єдине сховище даних. Зберігає все у data/db.json.
/// Реєструється як Singleton — один екземпляр на весь час роботи застосунку.
/// </summary>
public class JsonDatabase
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public List<Category> Categories { get; private set; } = new();
    public List<Tag>      Tags       { get; private set; } = new();
    public List<TodoTask> Tasks      { get; private set; } = new();

    public JsonDatabase(IWebHostEnvironment env)
    {
        var dir = Path.Combine(env.ContentRootPath, "data");
        Directory.CreateDirectory(dir);
        _filePath = Path.Combine(dir, "db.json");
        Load();
    }

    // ── LOAD ──────────────────────────────────────────────
    private void Load()
    {
        if (!File.Exists(_filePath))
        {
            Seed();
            SaveSync();
            return;
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            var root = JsonSerializer.Deserialize<DbRoot>(json, _jsonOpts);
            if (root is null) { Seed(); return; }

            Categories = root.Categories ?? new();
            Tags       = root.Tags       ?? new();
            Tasks      = root.Tasks      ?? new();

            // Відновлюємо навігаційні властивості після десеріалізації
            Relink();
        }
        catch
        {
            Seed();
            SaveSync();
        }
    }

    // ── RELINK navigation properties ──────────────────────
    private void Relink()
    {
        var catMap = Categories.ToDictionary(c => c.Id);
        var tagMap = Tags.ToDictionary(t => t.Id);

        foreach (var task in Tasks)
        {
            task.Category = task.CategoryId.HasValue && catMap.TryGetValue(task.CategoryId.Value, out var cat)
                ? cat : null;

            var linkedTags = new List<Tag>();
            foreach (var tid in task.TagIds)
                if (tagMap.TryGetValue(tid, out var tag))
                    linkedTags.Add(tag);
            task.Tags = linkedTags;
        }
    }

    // ── SEED ──────────────────────────────────────────────
    private void Seed()
    {
        Categories = new List<Category>
        {
            new() { Id = 1, Name = "Особисте",  ColorHex = "#4f86c6" },
            new() { Id = 2, Name = "Робота",    ColorHex = "#e07b54" },
            new() { Id = 3, Name = "Навчання",  ColorHex = "#57a773" }
        };
        Tags = new List<Tag>
        {
            new() { Id = 1, Name = "Робота" },
            new() { Id = 2, Name = "Дім" },
            new() { Id = 3, Name = "Терміново" },
            new() { Id = 4, Name = "Не терміново" }
        };
        Tasks = new List<TodoTask>();
    }

    // ── SAVE ──────────────────────────────────────────────
    public async Task SaveAsync()
    {
        await _lock.WaitAsync();
        try
        {
            // Перед збереженням синхронізуємо TagIds з колекцією Tags
            foreach (var task in Tasks)
                task.TagIds = task.Tags.Select(t => t.Id).ToList();

            var root = new DbRoot
            {
                Categories = Categories,
                Tags       = Tags,
                Tasks      = Tasks
            };
            var json = JsonSerializer.Serialize(root, _jsonOpts);
            await File.WriteAllTextAsync(_filePath, json);
        }
        finally
        {
            _lock.Release();
        }
    }

    private void SaveSync()
    {
        foreach (var task in Tasks)
            task.TagIds = task.Tags.Select(t => t.Id).ToList();

        var root = new DbRoot { Categories = Categories, Tags = Tags, Tasks = Tasks };
        File.WriteAllText(_filePath, JsonSerializer.Serialize(root, _jsonOpts));
    }

    // ── ID GENERATORS ─────────────────────────────────────
    public int NextCategoryId() => Categories.Count > 0 ? Categories.Max(c => c.Id) + 1 : 1;
    public int NextTagId()      => Tags.Count      > 0 ? Tags.Max(t => t.Id)      + 1 : 1;
    public int NextTaskId()     => Tasks.Count      > 0 ? Tasks.Max(t => t.Id)     + 1 : 1;
}

// ── DTO for serialization ──────────────────────────────────
internal class DbRoot
{
    public List<Category> Categories { get; set; } = new();
    public List<Tag>      Tags       { get; set; } = new();
    public List<TodoTask> Tasks      { get; set; } = new();
}
