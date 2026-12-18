using Foundly_V._01.Models;

namespace Foundly_V._01.ViewModels
{
    public class ItemDetailsViewModel
    {
        public FoundItem Item { get; set; } = null!;
        public List<FoundItem> SimilarItems { get; set; } = new();

        // Contact and pickup details are only shown to signed-in accounts.
        public bool CanSeeContact { get; set; }
    }
}
