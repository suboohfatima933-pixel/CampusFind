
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

        public LostItemsController(
            ILostItemRepository lostItemRepository,
            ICategoryRepository categoryRepository)
        {
            _lostItemRepository = lostItemRepository;
            _categoryRepository = categoryRepository;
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

            var results = lostItems.Select(item => new
            {
                item.LostItemId,
                item.ItemName,
                item.Description,
                item.CategoryId,
                item.Location,
                LostDate = item.LostDate.ToString("dd MMM yyyy"),
                item.ImagePath,
                item.Status
            });

            return Json(results);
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
            [Bind("CategoryId,ItemName,Description,Location,LostDate,ImagePath")] LostItem item)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(item);
            }

            item.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            item.Status = "Active";
            item.CreatedAt = DateTime.Now;

            await _lostItemRepository.AddAsync(item);

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
        }
    }
}
