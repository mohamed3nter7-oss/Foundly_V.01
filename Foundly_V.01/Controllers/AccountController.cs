using Foundly_V._01.Models;
using Foundly_V._01.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Foundly_V._01.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ---------- Register ----------

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                PhoneNumber = new string(model.PhoneNumber.Where(char.IsDigit).ToArray())
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    // The username is the email, so both "duplicate" errors mean the same thing
                    if (error.Code is "DuplicateUserName" or "DuplicateEmail")
                        ModelState.TryAddModelError(nameof(model.Email), "An account with this email already exists. Try logging in.");
                    else
                        ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            // Every new registration gets the User role
            await _userManager.AddToRoleAsync(user, Roles.User);
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["Welcome"] = $"Welcome to Foundly, {user.FirstName}. Your account is ready.";
            return RedirectToAction("Index", "Home");
        }

        // ---------- Login ----------

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Home");
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                // Only follow local URLs, so a link can't send the user to another site
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, result.IsLockedOut
                ? "Too many failed attempts. Try again in a few minutes."
                : "Check your email and password and try again.");
            return View(model);
        }

        // ---------- Logout ----------

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // ---------- Forgot password ----------
        // Sending email is out of scope for this project, so we don't reveal whether
        // the account exists; we tell the user how to get their password reset.

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Submitted = true;
            return View(model);
        }

        // ---------- Access denied ----------
        // [Authorize(Roles = "Admin")] sends signed-in non-admins here (see Program.cs).

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
