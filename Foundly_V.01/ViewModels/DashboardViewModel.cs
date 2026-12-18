using Foundly_V._01.Models;

namespace Foundly_V._01.ViewModels
{
    public class DashboardViewModel
    {
        public string AdminFirstName { get; set; } = "";
        public string Greeting { get; set; } = "Hello";

        public int TotalItems { get; set; }
        public int AvailableItems { get; set; }
        public int ClaimedItems { get; set; }
        public int AddedThisWeek { get; set; }
        public int AddedToday { get; set; }
        public int WithoutPhoto { get; set; }

        public List<FoundItem> RecentItems { get; set; } = new();
        public List<CategoryCount> ByCategory { get; set; } = new();

        public int Percent(int part) => TotalItems == 0 ? 0 : (int)Math.Round(100.0 * part / TotalItems);
    }

    public record CategoryCount(int CategoryId, string Name, int Count);
}
