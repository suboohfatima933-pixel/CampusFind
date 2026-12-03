
using CampusFind.Models;

namespace CampusFind.Interfaces
{
    public interface ILostItemRepository
    {
        Task<IEnumerable<LostItem>> GetAllAsync();
        Task<IEnumerable<LostItem>> SearchAsync(string? searchTerm, int? categoryId);
        Task<LostItem?> GetByIdAsync(int id);
        Task<int> AddAsync(LostItem item);
        Task<bool> UpdateAsync(LostItem item);
        Task<bool> UpdateStatusAsync(int id, string userId, string status);
        Task<bool> DeleteAsync(int id);
    }
}
