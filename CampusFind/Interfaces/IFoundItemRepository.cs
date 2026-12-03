
using CampusFind.Models;

namespace CampusFind.Interfaces
{
    public interface IFoundItemRepository
    {
        Task<IEnumerable<FoundItem>> GetAllAsync();
        Task<IEnumerable<FoundItem>> GetByUserIdAsync(string userId);
        Task<IEnumerable<FoundItem>> SearchAsync(string? searchTerm, int? categoryId);
        Task<FoundItem?> GetByIdAsync(int id);
        Task<int> AddAsync(FoundItem item);
        Task<bool> UpdateAsync(FoundItem item);
        Task<bool> DeleteAsync(int id);
    }
}
