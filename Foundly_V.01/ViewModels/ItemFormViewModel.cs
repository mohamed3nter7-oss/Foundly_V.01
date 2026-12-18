using System.ComponentModel.DataAnnotations;
using Foundly_V._01.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Foundly_V._01.ViewModels
{
    // Used by both Add item and Edit item (Views/Admin/_ItemForm.cshtml).
    public class ItemFormViewModel : IValidatableObject
    {
        public int Id { get; set; } // 0 when creating

        // ---- Item details ----

        [Required(ErrorMessage = "Give the item a name")]
        [StringLength(100)]
        [Display(Name = "Item name")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Choose a category")]
        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Choose where in Assiut the item was found")]
        [Display(Name = "Location in Assiut")]
        public string? Location { get; set; }

        [Required(ErrorMessage = "Add a short description so the owner can recognise it")]
        [StringLength(1000)]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Enter the date the item was found")]
        [Display(Name = "Date found")]
        public DateOnly? DateFound { get; set; }

        public ItemStatus Status { get; set; } = ItemStatus.Available;

        // ---- Photo ----

        public IFormFile? Photo { get; set; }       // a newly chosen file
        public string? CurrentImagePath { get; set; } // the saved photo (Edit only)
        public bool RemovePhoto { get; set; }        // Edit: the admin clicked "Remove photo"

        // ---- Contact & retrieval ----

        [Required(ErrorMessage = "Enter the office that holds the item")]
        [StringLength(150)]
        [Display(Name = "Responsible organization / office name")]
        public string OfficeName { get; set; } = "";

        [StringLength(100)]
        [Display(Name = "Contact person")]
        public string? ContactPerson { get; set; }

        // 10–11 digits starting with 0, spaces allowed: "088 000 0141" or "010 1234 5678"
        [Required(ErrorMessage = "Enter a full phone number with the area code, like 088 000 0141")]
        [RegularExpression(@"^\s*0(\s*\d){9,10}\s*$", ErrorMessage = "Enter a full phone number with the area code, like 088 000 0141")]
        [Display(Name = "Contact phone number")]
        public string ContactPhone { get; set; } = "";

        [Required(ErrorMessage = "Enter the full address where the owner picks it up")]
        [StringLength(300)]
        [Display(Name = "Retrieval location (full address)")]
        public string RetrievalAddress { get; set; } = "";

        [StringLength(150)]
        [Display(Name = "Office hours")]
        public string? OfficeHours { get; set; }

        public bool ByPhone { get; set; } = true;
        public bool InPerson { get; set; } = true;
        public bool ByWhatsApp { get; set; }

        // ---- Shown on the Edit page only ----
        public string? Reference { get; set; }
        public DateTime? CreatedAt { get; set; }

        // ---- Dropdown options (filled by the controller) ----
        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> Locations { get; set; } = new();

        // Rules that involve more than one field, or "today", checked on the server.
        // (site.js checks the same things in the browser.)
        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (!ByPhone && !InPerson && !ByWhatsApp)
                yield return new ValidationResult("Choose at least one contact method.", new[] { nameof(ByPhone) });

            if (DateFound > DateOnly.FromDateTime(DateTime.Today))
                yield return new ValidationResult("The date found can’t be in the future.", new[] { nameof(DateFound) });
        }

        // ---- Mapping between the form and the database entity ----

        public static ItemFormViewModel FromEntity(FoundItem item) => new()
        {
            Id = item.Id,
            Name = item.Name,
            CategoryId = item.CategoryId,
            Location = item.Location,
            Description = item.Description,
            DateFound = item.DateFound,
            Status = item.Status,
            CurrentImagePath = item.ImagePath,
            OfficeName = item.OfficeName,
            ContactPerson = item.ContactPerson,
            ContactPhone = item.ContactPhone,
            RetrievalAddress = item.RetrievalAddress,
            OfficeHours = item.OfficeHours,
            ByPhone = item.ByPhone,
            InPerson = item.InPerson,
            ByWhatsApp = item.ByWhatsApp,
            Reference = item.Reference,
            CreatedAt = item.CreatedAt
        };

        // Copies the form values onto the entity (the photo is handled by the controller).
        public void ApplyTo(FoundItem item)
        {
            item.Name = Name.Trim();
            item.CategoryId = CategoryId!.Value;
            item.Location = Location!;
            item.Description = Description.Trim();
            item.DateFound = DateFound!.Value;
            item.Status = Status;
            item.OfficeName = OfficeName.Trim();
            item.ContactPerson = string.IsNullOrWhiteSpace(ContactPerson) ? null : ContactPerson.Trim();
            item.ContactPhone = ContactPhone.Trim();
            item.RetrievalAddress = RetrievalAddress.Trim();
            item.OfficeHours = string.IsNullOrWhiteSpace(OfficeHours) ? null : OfficeHours.Trim();
            item.ByPhone = ByPhone;
            item.InPerson = InPerson;
            item.ByWhatsApp = ByWhatsApp;
        }
    }
}
