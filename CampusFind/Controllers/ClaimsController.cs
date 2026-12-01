
using System.Security.Claims;
using CampusFind.Interfaces;
using CampusFind.Models;
using CampusFind.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace CampusFind.Controllers
{
    [Authorize]
    public class ClaimsController : Controller
    {
        private readonly IClaimRepository _claimRepository;
        private readonly IFoundItemRepository _foundItemRepository;
        private readonly IHubContext<NotificationsHub> _hubContext;

        public ClaimsController(
            IClaimRepository claimRepository,
            IFoundItemRepository foundItemRepository,
            IHubContext<NotificationsHub> hubContext)
        {
            _claimRepository = claimRepository;
            _foundItemRepository = foundItemRepository;
            _hubContext = hubContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int foundItemId)
        {
            var foundItem = await _foundItemRepository.GetByIdAsync(foundItemId);

            if (foundItem == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (foundItem.UserId != currentUserId)
            {
                return Forbid();
            }

            var claims = await _claimRepository.GetByFoundItemIdAsync(foundItemId);

            ViewBag.FoundItemId = foundItemId;

            return View(claims);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int foundItemId)
        {
            var foundItem = await _foundItemRepository.GetByIdAsync(foundItemId);

            if (foundItem == null)
            {
                return NotFound();
            }

            ViewBag.FoundItem = foundItem;

            return View(new ItemClaim { FoundItemId = foundItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FoundItemId,Message")] ItemClaim claim)
        {
            var foundItem = await _foundItemRepository.GetByIdAsync(claim.FoundItemId);

            if (foundItem == null)
            {
                return NotFound();
            }

            if (foundItem.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                ModelState.AddModelError(string.Empty, "You cannot claim an item that you reported.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.FoundItem = foundItem;
                return View(claim);
            }

            claim.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            claim.Status = "Pending";
            claim.CreatedAt = DateTime.Now;

            await _claimRepository.AddAsync(claim);

            await _hubContext.Clients
                .User(foundItem.UserId)
                .SendAsync(
                    "ReceiveNotification",
                    "Someone has submitted a claim on your found item: " + foundItem.ItemName);

            return RedirectToAction("Index", "FoundItems");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int claimId,
            int foundItemId,
            string status)
        {
            var foundItem = await _foundItemRepository.GetByIdAsync(foundItemId);

            if (foundItem == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (foundItem.UserId != currentUserId)
            {
                return Forbid();
            }

            if (status != "Approved" && status != "Rejected")
            {
                return BadRequest();
            }

            var claims = await _claimRepository.GetByFoundItemIdAsync(foundItemId);
            var claim = claims.FirstOrDefault(c => c.ClaimId == claimId);

            if (claim == null)
            {
                return NotFound();
            }

            var updated = await _claimRepository.UpdateStatusAsync(
                claimId,
                foundItemId,
                status);

            if (updated)
            {
                await _hubContext.Clients
                    .User(claim.UserId)
                    .SendAsync(
                        "ReceiveNotification",
                        "Your claim for " + foundItem.ItemName + " has been " + status.ToLower() + ".");
            }

            return RedirectToAction(nameof(Index), new { foundItemId });
        }
    }
}
