
using System.Security.Claims;
using CampusFind.Interfaces;
using CampusFind.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusFind.Controllers
{
    [Authorize]
    public class LostItemsController : Controller
    {
        private readonly ILostItemRepository _lostItemRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _environment;

        public LostItemsController(
            ILostItemRepository lostItemRepository,
            ICategoryRepository categoryRepository,
            IWebHostEnvironment environment)
        {
            _lostItemRepository = lostItemRepository;
            _categoryRepository = categoryRepository;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lostItems = await _lostItemRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");

            return View(lostItems);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Search(string? searchTerm, int? categoryId)
        {
            HttpContext.Session.SetString("LastSearchTerm", searchTerm ?? "");
            HttpContext.Session.SetString("LastCategoryId", categoryId?.ToString() ?? "");

            var lostItems = await _lostItemRepository.SearchAsync(searchTerm, categoryId);
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var results = lostItems.Select(item => new
            {
                item.LostItemId,
                item.ItemName,
                item.Description,
                item.CategoryId,
                item.Location,
                LostDate = item.LostDate.ToString("dd MMM yyyy"),
                item.ImagePath,
                item.Status,
                IsOwner = currentUserId != null && item.UserId == currentUserId
            });

            return Json(results);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRecovered(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var updated = await _lostItemRepository.UpdateStatusAsync(
                id,
                userId,
                "Recovered");

            if (!updated)
            {
                TempData["ErrorMessage"] = "This report could not be updated. It may not belong to your account or may already be recovered.";
            }
            else
            {
                TempData["SuccessMessage"] = "Your lost item report has been marked as recovered.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CategoryId,ItemName,Description,Location,LostDate")] LostItem item,
            IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("imageFile", "Only JPG, JPEG, PNG, and WEBP images are allowed.");
                }
                else if (imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("imageFile", "The image size must not exceed 5 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(item);
            }

            item.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            item.Status = "Active";
            item.CreatedAt = DateTime.Now;
            item.ImagePath = await SaveImageAsync(imageFile);

            await _lostItemRepository.AddAsync(item);

            return RedirectToAction(nameof(Index));
        }

        private async Task<string?> SaveImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return null;
            }

            var uploadFolder = Path.Combine(_environment.WebRootPath, "uploads", "lost");
            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName).ToLowerInvariant()}";
            var filePath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/uploads/lost/{fileName}";
        }

        private async Task LoadCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
        }
    }
}
