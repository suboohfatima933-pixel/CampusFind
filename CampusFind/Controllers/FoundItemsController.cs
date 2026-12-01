
using System.Security.Claims;
using CampusFind.Interfaces;
using CampusFind.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusFind.Controllers
{
    [Authorize]
    public class FoundItemsController : Controller
    {
        private readonly IFoundItemRepository _foundItemRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _environment;

        public FoundItemsController(
            IFoundItemRepository foundItemRepository,
            ICategoryRepository categoryRepository,
            IWebHostEnvironment environment)
        {
            _foundItemRepository = foundItemRepository;
            _categoryRepository = categoryRepository;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var foundItems = await _foundItemRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");

            return View(foundItems);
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
            [Bind("CategoryId,ItemName,Description,Location,FoundDate")] FoundItem item,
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
            item.Status = "Available";
            item.CreatedAt = DateTime.Now;
            item.ImagePath = await SaveImageAsync(imageFile);

            await _foundItemRepository.AddAsync(item);

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Search(string? searchTerm, int? categoryId)
        {
            var foundItems = await _foundItemRepository.SearchAsync(searchTerm, categoryId);

            var results = foundItems.Select(item => new
            {
                item.FoundItemId,
                item.ItemName,
                item.Description,
                item.CategoryId,
                item.Location,
                FoundDate = item.FoundDate.ToString("dd MMM yyyy"),
                item.ImagePath,
                item.Status
            });

            return Json(results);
        }

        private async Task<string?> SaveImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return null;
            }

            var uploadFolder = Path.Combine(_environment.WebRootPath, "uploads", "found");
            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName).ToLowerInvariant()}";
            var filePath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/uploads/found/{fileName}";
        }

        private async Task LoadCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
        }
    }
}
