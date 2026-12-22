
using CampusFind.Interfaces;
using CampusFind.Models;
using CampusFind.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILostItemRepository _lostItemRepository;
        private readonly IFoundItemRepository _foundItemRepository;
        private readonly IClaimRepository _claimRepository;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            ILostItemRepository lostItemRepository,
            IFoundItemRepository foundItemRepository,
            IClaimRepository claimRepository)
        {
            _userManager = userManager;
            _lostItemRepository = lostItemRepository;
            _foundItemRepository = foundItemRepository;
            _claimRepository = claimRepository;
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            var model = new List<AdminUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new AdminUserViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    RollNumber = user.RollNumber,
                    Department = user.Department,
                    Role = string.Join(", ", roles)
                });
            }

            return View(model);
        }

        public async Task<IActionResult> LostItems()
        {
            var items = await _lostItemRepository.GetAllAsync();
            var users = await _userManager.Users.ToListAsync();
            var userLookup = users.ToDictionary(u => u.Id);

            var model = items.Select(item => new AdminLostItemViewModel
            {
                LostItemId = item.LostItemId,
                ItemName = item.ItemName,
                Description = item.Description,
                Location = item.Location,
                LostDate = item.LostDate,
                ImagePath = item.ImagePath,
                Status = item.Status,
                StudentName = userLookup.TryGetValue(item.UserId, out var user)
                    ? user.FullName
                    : "Unknown",
                StudentEmail = userLookup.TryGetValue(item.UserId, out user)
                    ? user.Email ?? string.Empty
                    : string.Empty
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> FoundItems()
        {
            var items = await _foundItemRepository.GetAllAsync();
            var users = await _userManager.Users.ToListAsync();
            var userLookup = users.ToDictionary(u => u.Id);

            var model = items.Select(item =>
            {
                userLookup.TryGetValue(item.UserId, out var user);

                return new AdminFoundItemViewModel
                {
                    FoundItemId = item.FoundItemId,
                    ItemName = item.ItemName,
                    Description = item.Description,
                    Location = item.Location,
                    FoundDate = item.FoundDate,
                    ImagePath = item.ImagePath,
                    Status = item.Status,
                    StudentName = user?.FullName ?? "Unknown",
                    StudentEmail = user?.Email ?? string.Empty
                };
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Claims()
        {
            var foundItems = await _foundItemRepository.GetAllAsync();
            var users = await _userManager.Users.ToListAsync();
            var userLookup = users.ToDictionary(u => u.Id);
            var model = new List<AdminClaimViewModel>();

            foreach (var item in foundItems)
            {
                var claims = await _claimRepository.GetByFoundItemIdAsync(item.FoundItemId);

                foreach (var claim in claims)
                {
                    userLookup.TryGetValue(claim.UserId, out var claimant);

                    model.Add(new AdminClaimViewModel
                    {
                        ClaimId = claim.ClaimId,
                        FoundItemId = claim.FoundItemId,
                        FoundItemName = item.ItemName,
                        ClaimantName = claimant?.FullName ?? "Unknown",
                        ClaimantEmail = claimant?.Email ?? string.Empty,
                        Message = claim.Message,
                        Status = claim.Status,
                        CreatedAt = claim.CreatedAt
                    });
                }
            }

            return View(model.OrderByDescending(c => c.CreatedAt).ToList());
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.CountAsync();
            var lostItems = (await _lostItemRepository.GetAllAsync()).ToList();
            var foundItems = (await _foundItemRepository.GetAllAsync()).ToList();
            var claims = new List<ItemClaim>();

            foreach (var item in foundItems)
            {
                var itemClaims = await _claimRepository.GetByFoundItemIdAsync(item.FoundItemId);
                claims.AddRange(itemClaims);
            }

            var model = new AdminDashboardViewModel
            {
                TotalUsers = users,
                TotalLostItems = lostItems.Count,
                TotalFoundItems = foundItems.Count,
                TotalClaims = claims.Count,
                PendingClaims = claims.Count(c => c.Status == "Pending")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLostItemStatus(int id, string status)
        {
            var allowedStatuses = new[] { "Active", "Recovered" };

            if (!allowedStatuses.Contains(status))
                return BadRequest();

            var item = await _lostItemRepository.GetByIdAsync(id);

            if (item == null)
                return NotFound();

            item.Status = status;

            var updated = await _lostItemRepository.UpdateAsync(item);

            if (!updated)
                return NotFound();

            TempData["Success"] = "Lost item status updated successfully.";

            return RedirectToAction(nameof(LostItems));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteLostItem(int id)
        {
            var item = await _lostItemRepository.GetByIdAsync(id);

            if (item == null)
                return NotFound();

            var deleted = await _lostItemRepository.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["Success"] = "Lost item deleted successfully.";

            return RedirectToAction(nameof(LostItems));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFoundItemStatus(int id, string status)
        {
            var allowedStatuses = new[] { "Available", "Returned" };

            if (!allowedStatuses.Contains(status))
                return BadRequest();

            var item = await _foundItemRepository.GetByIdAsync(id);

            if (item == null)
                return NotFound();

            item.Status = status;

            var updated = await _foundItemRepository.UpdateAsync(item);

            if (!updated)
                return NotFound();

            TempData["Success"] = "Found item status updated successfully.";

            return RedirectToAction(nameof(FoundItems));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFoundItem(int id)
        {
            var item = await _foundItemRepository.GetByIdAsync(id);

            if (item == null)
                return NotFound();

            var deleted = await _foundItemRepository.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["Success"] = "Found item deleted successfully.";

            return RedirectToAction(nameof(FoundItems));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateClaimStatus(int claimId, int foundItemId, string status)
        {
            var allowedStatuses = new[] { "Approved", "Rejected" };

            if (!allowedStatuses.Contains(status))
                return BadRequest();

            var foundItem = await _foundItemRepository.GetByIdAsync(foundItemId);

            if (foundItem == null)
                return NotFound();

            var claims = await _claimRepository.GetByFoundItemIdAsync(foundItemId);
            var claim = claims.FirstOrDefault(c => c.ClaimId == claimId);

            if (claim == null || claim.Status != "Pending")
                return NotFound();

            var updated = await _claimRepository.UpdateStatusAsync(claimId, foundItemId, status);

            if (!updated)
            {
                TempData["Error"] = "Unable to update claim status.";
                return RedirectToAction(nameof(Claims));
            }

            if (status == "Approved")
            {
                foundItem.Status = "Returned";
                await _foundItemRepository.UpdateAsync(foundItem);
            }

            TempData["Success"] = $"Claim {status.ToLower()} successfully.";

            return RedirectToAction(nameof(Claims));
        }
    }
}
