using Foundly_V._01.Models;

namespace Foundly_V._01.ViewModels
{
    // Data for both homepages: the public landing page and the signed-in User's homepage.
    public class HomeViewModel
    {
        public string? FirstName { get; set; }
        public string? WelcomeMessage { get; set; }

        public int TotalItems { get; set; }
        public int ClaimedItems { get; set; }
        public int FoundToday { get; set; }
        public int NearUniversity { get; set; }
        public int CollectionPoints { get; set; }

        public List<FoundItem> RecentItems { get; set; } = new();
        public List<FoundItem> FeaturedItems { get; set; } = new();
        public List<CategoryCount> Categories { get; set; } = new();

        public int CountFor(int categoryId) =>
            Categories.FirstOrDefault(c => c.CategoryId == categoryId)?.Count ?? 0;
    }
}
