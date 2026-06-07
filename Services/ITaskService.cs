using SmartHub.Models;

namespace SmartHub.Services;

public interface ITaskService
{
    Task<List<TodoTask>> GetAllAsync(int? categoryId = null, int? tagId = null);
    Task<TodoTask?> GetByIdAsync(int id);
    Task CreateAsync(TodoTask task, List<int> tagIds);
    Task ToggleDoneAsync(int id);
    Task DeleteAsync(int id);
}
