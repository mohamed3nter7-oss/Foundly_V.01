using System.ComponentModel.DataAnnotations;

namespace Foundly_V._01.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Enter your email address")]
        [EmailAddress(ErrorMessage = "Enter a valid email, like name@example.com")]
        [Display(Name = "Email address")]
        public string Email { get; set; } = "";

        // true after the form was submitted, to show the confirmation panel
        public bool Submitted { get; set; }
    }
}
