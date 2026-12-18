using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Foundly_V._01.Models
{
    // Identity user with the extra fields from the Register page.
    // Email, PhoneNumber and the password hash come from IdentityUser.
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = "";

        [Required, StringLength(50)]
        public string LastName { get; set; } = "";
    }
}
