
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

        public FoundItemsController(
            IFoundItemRepository foundItemRepository,
            ICategoryRepository categoryRepository)
        {
            _foundItemRepository = foundItemRepository;
            _categoryRepository = categoryRepository;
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
            [Bind("CategoryId,ItemName,Description,Location,FoundDate,ImagePath")] FoundItem item)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(item);
            }

            item.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            item.Status = "Available";
            item.CreatedAt = DateTime.Now;

            await _foundItemRepository.AddAsync(item);

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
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

    }
}
