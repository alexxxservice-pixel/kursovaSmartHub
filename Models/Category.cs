using System.Text.Json.Serialization;

namespace SmartHub.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#6c757d";

    [JsonIgnore]
    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
