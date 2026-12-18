using System.Diagnostics;
using Foundly_V._01.Data;
using Foundly_V._01.Helpers;
using Foundly_V._01.Models;
using Foundly_V._01.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Foundly_V._01.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(AppDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET /  — one URL, three homepages:
        //   Admin     → the admin dashboard
        //   User      → "Welcome back" homepage (Views/Home/UserHome.cshtml)
        //   anonymous → public landing page (Views/Home/Index.cshtml)
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole(Roles.Admin))
                return RedirectToAction("Index", "Admin");

            var today = DateOnly.FromDateTime(DateTime.Today);
            var items = _db.FoundItems.Include(i => i.Category);

            var model = new HomeViewModel
            {
                TotalItems = await _db.FoundItems.CountAsync(),
                ClaimedItems = await _db.FoundItems.CountAsync(i => i.Status == ItemStatus.Claimed),
                FoundToday = await _db.FoundItems.CountAsync(i => i.DateFound == today),
                NearUniversity = await _db.FoundItems.CountAsync(i => i.Location == "Assiut University"),
                CollectionPoints = Offices.All.Length,
                RecentItems = await items
                    .OrderByDescending(i => i.DateFound).ThenByDescending(i => i.Id)
                    .Take(4).ToListAsync(),
                FeaturedItems = await items
                    .Where(i => i.Status == ItemStatus.Available)
                    .OrderByDescending(i => i.DateFound).ThenByDescending(i => i.Id)
                    .Take(6).ToListAsync(),
                Categories = await _db.Categories
                    .OrderBy(c => c.Id)
                    .Select(c => new CategoryCount(c.Id, c.Name, c.Items.Count))
                    .ToListAsync()
            };

            if (User.Identity?.IsAuthenticated != true)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            model.FirstName = user?.FirstName;
            model.WelcomeMessage = TempData["Welcome"] as string;
            return View("UserHome", model);
        }

        // GET /Home/Status/404 — shown for error status codes (see UseStatusCodePagesWithReExecute).
        public IActionResult Status(int id)
        {
            Response.StatusCode = id;
            return View(id);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
