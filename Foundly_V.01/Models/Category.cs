using System.ComponentModel.DataAnnotations;

namespace Foundly_V._01.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        public List<FoundItem> Items { get; set; } = new();
    }
}
