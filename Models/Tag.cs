using System.Text.Json.Serialization;

namespace SmartHub.Models;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
