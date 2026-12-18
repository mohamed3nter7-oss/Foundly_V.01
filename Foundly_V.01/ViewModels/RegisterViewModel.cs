using System.ComponentModel.DataAnnotations;

namespace Foundly_V._01.ViewModels
{
    // The rules here run twice: in the browser (jQuery unobtrusive validation)
    // and on the server (ModelState.IsValid).
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Enter your first name")]
        [StringLength(50)]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Enter your last name")]
        [StringLength(50)]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Enter a valid email, like name@example.com")]
        [EmailAddress(ErrorMessage = "Enter a valid email, like name@example.com")]
        public string Email { get; set; } = "";

        // Egyptian mobile: 11 digits starting with 01 (spaces allowed, e.g. "010 1234 5678")
        [Required(ErrorMessage = "Enter an 11-digit Egyptian mobile number")]
        [RegularExpression(@"^\s*0\s*1(\s*\d){9}\s*$", ErrorMessage = "Enter an 11-digit Egyptian mobile number")]
        [Display(Name = "Phone number")]
        public string PhoneNumber { get; set; } = "";

        [Required(ErrorMessage = "Use at least 8 characters, including a number")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters, including a number")]
        [RegularExpression(@"^(?=.*\d).+$", ErrorMessage = "Use at least 8 characters, including a number")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Confirm your password")]
        [Compare(nameof(Password), ErrorMessage = "Passwords don’t match")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = "";
    }
}
