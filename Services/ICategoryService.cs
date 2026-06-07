using SmartHub.Models;

namespace SmartHub.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task CreateAsync(Category category);
    Task DeleteAsync(int id);
}
