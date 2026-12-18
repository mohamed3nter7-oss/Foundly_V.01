using Foundly_V._01.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Foundly_V._01.ViewModels
{
    public class ManageItemsViewModel
    {
        // Filters (bound from the query string: /Admin/Items?q=wallet&categoryId=4&status=Available)
        public string? Q { get; set; }
        public int? CategoryId { get; set; }
        public ItemStatus? Status { get; set; }

        public List<FoundItem> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public List<SelectListItem> Categories { get; set; } = new();
    }
}
