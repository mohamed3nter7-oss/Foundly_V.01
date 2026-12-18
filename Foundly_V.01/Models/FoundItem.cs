using System.ComponentModel.DataAnnotations;

namespace Foundly_V._01.Models
{
    public class FoundItem
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, StringLength(1000)]
        public string Description { get; set; } = "";

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required, StringLength(100)]
        public string Location { get; set; } = "";

        public DateOnly DateFound { get; set; }

        // "/uploads/xxxx.jpg" or null (the view shows a placeholder)
        public string? ImagePath { get; set; }

        public ItemStatus Status { get; set; } = ItemStatus.Available;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Contact & retrieval details (shown on the Details page to signed-in users)
        [Required, StringLength(150)]
        public string OfficeName { get; set; } = "";

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [Required, StringLength(30)]
        public string ContactPhone { get; set; } = "";

        [Required, StringLength(300)]
        public string RetrievalAddress { get; set; } = "";

        [StringLength(150)]
        public string? OfficeHours { get; set; }

        public bool ByPhone { get; set; }
        public bool InPerson { get; set; }
        public bool ByWhatsApp { get; set; }

        // ---- Computed, not stored in the database (ignored in AppDbContext) ----

        public string Reference => $"FND-{Id:D4}";

        // The photo to show: the uploaded one, or a placeholder
        public string ImageUrl => ImagePath ?? "/img/item-placeholder.svg";
    }
}
