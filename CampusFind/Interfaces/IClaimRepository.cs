
using CampusFind.Models;

namespace CampusFind.Interfaces
{
    public interface IClaimRepository
    {
        Task<IEnumerable<ItemClaim>> GetByFoundItemIdAsync(int foundItemId);
        Task<IEnumerable<ItemClaim>> GetByOwnerIdAsync(string ownerId);
        Task<int> AddAsync(ItemClaim claim);
        Task<bool> UpdateStatusAsync(int claimId, int foundItemId, string status);
    }
}
