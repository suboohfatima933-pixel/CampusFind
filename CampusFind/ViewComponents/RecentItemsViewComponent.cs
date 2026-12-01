
using CampusFind.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.ViewComponents
{
    public class RecentItemsViewComponent : ViewComponent
    {
        private readonly ILostItemRepository _lostItemRepository;
        private readonly IFoundItemRepository _foundItemRepository;

        public RecentItemsViewComponent(
            ILostItemRepository lostItemRepository,
            IFoundItemRepository foundItemRepository)
        {
            _lostItemRepository = lostItemRepository;
            _foundItemRepository = foundItemRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var lostItems = await _lostItemRepository.GetAllAsync();
            var foundItems = await _foundItemRepository.GetAllAsync();

            var recentItems = lostItems
                .Select(item => new
                {
                    item.ItemName,
                    item.Description,
                    item.Location,
                    Date = item.LostDate,
                    Type = "Lost"
                })
                .Concat(foundItems.Select(item => new
                {
                    item.ItemName,
                    item.Description,
                    item.Location,
                    Date = item.FoundDate,
                    Type = "Found"
                }))
                .OrderByDescending(item => item.Date)
                .Take(6)
                .ToList();

            return View(recentItems);
        }
    }
}
