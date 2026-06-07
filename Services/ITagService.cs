using SmartHub.Models;

namespace SmartHub.Services;

public interface ITagService
{
    Task<List<Tag>> GetAllAsync();
    Task CreateAsync(Tag tag);
    Task DeleteAsync(int id);
}
