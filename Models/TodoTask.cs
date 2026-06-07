using System.Text.Json.Serialization;

namespace SmartHub.Models;

public class TodoTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Body { get; set; }
    public bool IsDone { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? CategoryId { get; set; }

    // Зберігається у JSON для відновлення зв'язків
    public List<int> TagIds { get; set; } = new();

    // Навігаційні властивості — НЕ серіалізуємо, відновлюємо вручну
    [JsonIgnore]
    public Category? Category { get; set; }

    [JsonIgnore]
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
