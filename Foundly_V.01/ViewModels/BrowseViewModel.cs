using Foundly_V._01.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Foundly_V._01.ViewModels
{
    // Browse page: the filters come in from the query string (?q=wallet&categoryId=4)
    // and the matching items go out to the view.
    public class BrowseViewModel
    {
        public const int PageSize = 12;

        // Filters
        public string? Q { get; set; }
        public int? CategoryId { get; set; }
        public string? Location { get; set; }
        public string? Date { get; set; }      // "today", "7" or "30" days; empty = any time
        public ItemStatus? Status { get; set; }
        public string? Sort { get; set; }      // "old" = oldest first; empty = newest first
        public int Page { get; set; } = 1;

        // Results
        public List<FoundItem> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public bool HasMore => Page * PageSize < TotalCount;

        // Dropdown options
        public List<SelectListItem> Categories { get; set; } = new();

        public static readonly Dictionary<string, string> DateOptions = new()
        {
            ["today"] = "Today",
            ["7"] = "Last 7 days",
            ["30"] = "Last 30 days"
        };

        public bool HasFilters =>
            !string.IsNullOrWhiteSpace(Q) || CategoryId != null || !string.IsNullOrEmpty(Location)
            || !string.IsNullOrEmpty(Date) || Status != null;
    }
}
