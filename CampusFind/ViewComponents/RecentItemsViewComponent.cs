
using CampusFind.Interfaces;
using CampusFind.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace CampusFind.ViewComponents
{
    public class RecentItemsViewComponent : ViewComponent
    {
        private readonly ILostItemRepository _lostItemRepository;
        private readonly IFoundItemRepository _foundItemRepository;
        private readonly IMemoryCache _memoryCache;

        public RecentItemsViewComponent(
            ILostItemRepository lostItemRepository,
            IFoundItemRepository foundItemRepository,
            IMemoryCache memoryCache)
        {
            _lostItemRepository = lostItemRepository;
            _foundItemRepository = foundItemRepository;
            _memoryCache = memoryCache;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var recentItems = await _memoryCache.GetOrCreateAsync(
                "CampusFind_RecentItems",
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);

                    var lostItems = await _lostItemRepository.GetAllAsync();
                    var foundItems = await _foundItemRepository.GetAllAsync();

                    return lostItems
                        .Select(item => new RecentItemViewModel
                        {
                            ItemName = item.ItemName,
                            Description = item.Description,
                            Location = item.Location,
                            Date = item.LostDate,
                            Type = "Lost",
                            ImagePath = item.ImagePath
                        })
                        .Concat(foundItems.Select(item => new RecentItemViewModel
                        {
                            ItemName = item.ItemName,
                            Description = item.Description,
                            Location = item.Location,
                            Date = item.FoundDate,
                            Type = "Found",
                            ImagePath = item.ImagePath
                        }))
                        .OrderByDescending(item => item.Date)
                        .Take(6)
                        .ToList();
                });

            return View(recentItems ?? new List<RecentItemViewModel>());
        }
    }
}
