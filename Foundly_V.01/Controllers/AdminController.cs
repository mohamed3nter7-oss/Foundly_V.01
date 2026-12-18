using Foundly_V._01.Data;
using Foundly_V._01.Helpers;
using Foundly_V._01.Models;
using Foundly_V._01.Services;
using Foundly_V._01.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Foundly_V._01.Controllers
{
    // Every action here is for admins only. A signed-in User gets "Access denied",
    // an anonymous visitor is sent to the Login page.
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ImageStorage _images;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(AppDbContext db, ImageStorage images, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _images = images;
            _userManager = userManager;
        }

        // ---------- Dashboard: GET /Admin ----------

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var weekAgo = DateTime.UtcNow.AddDays(-7);
            var startOfTodayUtc = today.ToUniversalTime();
            var user = await _userManager.GetUserAsync(User);

            var model = new DashboardViewModel
            {
                AdminFirstName = user?.FirstName ?? "Admin",
                Greeting = DateTime.Now.Hour switch { < 12 => "Good morning", < 18 => "Good afternoon", _ => "Good evening" },
                TotalItems = await _db.FoundItems.CountAsync(),
                AvailableItems = await _db.FoundItems.CountAsync(i => i.Status == ItemStatus.Available),
                ClaimedItems = await _db.FoundItems.CountAsync(i => i.Status == ItemStatus.Claimed),
                AddedThisWeek = await _db.FoundItems.CountAsync(i => i.CreatedAt >= weekAgo),
                AddedToday = await _db.FoundItems.CountAsync(i => i.CreatedAt >= startOfTodayUtc),
                WithoutPhoto = await _db.FoundItems.CountAsync(i => i.ImagePath == null),
                RecentItems = await _db.FoundItems.AsNoTracking()
                    .OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id)
                    .Take(5).ToListAsync(),
                ByCategory = await _db.Categories.AsNoTracking()
                    .OrderBy(c => c.Id)
                    .Select(c => new CategoryCount(c.Id, c.Name, c.Items.Count))
                    .ToListAsync()
            };

            return View(model);
        }

        // ---------- Manage items: GET /Admin/Items?q=&categoryId=&status= ----------

        public async Task<IActionResult> Items(ManageItemsViewModel filter)
        {
            var query = _db.FoundItems.AsNoTracking().Include(i => i.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Q))
            {
                var q = filter.Q.Trim();
                // "#FND-0142", "FND-0142" or "142" also finds the item by its reference
                var reference = q.TrimStart('#').ToUpperInvariant();
                if (reference.StartsWith("FND-")) reference = reference[4..];
                var id = int.TryParse(reference, out var number) ? number : -1;

                query = query.Where(i => i.Name.Contains(q) || i.Description.Contains(q) || i.Id == id);
            }
            if (filter.CategoryId.HasValue)
                query = query.Where(i => i.CategoryId == filter.CategoryId);
            if (filter.Status.HasValue)
                query = query.Where(i => i.Status == filter.Status);

            filter.Items = await query.OrderByDescending(i => i.DateFound).ThenByDescending(i => i.Id).ToListAsync();
            filter.TotalCount = await _db.FoundItems.CountAsync();
            filter.Categories = await CategoryOptions();

            return View(filter);
        }

        // ---------- Create: GET/POST /Admin/Create ----------

        public async Task<IActionResult> Create()
        {
            var model = new ItemFormViewModel { DateFound = DateOnly.FromDateTime(DateTime.Today) };
            await FillOptions(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemFormViewModel model)
        {
            CheckPhoto(model);
            if (!ModelState.IsValid)
            {
                await FillOptions(model);
                return View(model);
            }

            var item = new FoundItem { CreatedAt = DateTime.UtcNow };
            model.ApplyTo(item);
            if (model.Photo != null)
                item.ImagePath = await _images.SaveAsync(model.Photo);

            _db.FoundItems.Add(item);
            await _db.SaveChangesAsync();

            TempData["Toast"] = $"“{item.Name}” was added as #{item.Reference}.";
            return RedirectToAction(nameof(Items));
        }

        // ---------- Edit: GET/POST /Admin/Edit/5 ----------

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.FoundItems.FindAsync(id);
            if (item == null) return NotFound();

            var model = ItemFormViewModel.FromEntity(item);
            await FillOptions(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ItemFormViewModel model)
        {
            var item = await _db.FoundItems.FindAsync(id);
            if (item == null) return NotFound();

            CheckPhoto(model);
            if (!ModelState.IsValid)
            {
                // Values that are not posted back with the form
                model.Id = id;
                model.CurrentImagePath = item.ImagePath;
                model.Reference = item.Reference;
                model.CreatedAt = item.CreatedAt;
                await FillOptions(model);
                return View(model);
            }

            model.ApplyTo(item);

            if (model.Photo != null)
            {
                // A new photo replaces the old one
                _images.Delete(item.ImagePath);
                item.ImagePath = await _images.SaveAsync(model.Photo);
            }
            else if (model.RemovePhoto)
            {
                _images.Delete(item.ImagePath);
                item.ImagePath = null;
            }

            await _db.SaveChangesAsync();

            TempData["Toast"] = $"Changes to “{item.Name}” were saved.";
            return RedirectToAction(nameof(Items));
        }

        // ---------- Delete: POST /Admin/Delete/5 (called by site.js, returns JSON) ----------

        [HttpPost]
        [ValidateAntiForgeryToken] // the token is sent in the "RequestVerificationToken" header
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.FoundItems.FindAsync(id);
            if (item == null) return NotFound(new { ok = false, message = "This item no longer exists." });

            _db.FoundItems.Remove(item);
            await _db.SaveChangesAsync();
            _images.Delete(item.ImagePath);

            return Json(new { ok = true, message = $"“{item.Name}” was deleted." });
        }

        // ---------- Toggle status: POST /Admin/ToggleStatus/5 (called by site.js, returns JSON) ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var item = await _db.FoundItems.FindAsync(id);
            if (item == null) return NotFound(new { ok = false, message = "This item no longer exists." });

            item.Status = item.Status == ItemStatus.Available ? ItemStatus.Claimed : ItemStatus.Available;
            await _db.SaveChangesAsync();

            return Json(new
            {
                ok = true,
                status = item.Status.ToString(),
                message = $"“{item.Name}” is now {item.Status.ToString().ToLower()}."
            });
        }

        // ---------- Helpers ----------

        // Adds an error to ModelState when the uploaded photo is not acceptable.
        private void CheckPhoto(ItemFormViewModel model)
        {
            if (model.Photo == null) return;
            var error = _images.Validate(model.Photo);
            if (error != null) ModelState.AddModelError(nameof(model.Photo), error);
        }

        private async Task<List<SelectListItem>> CategoryOptions() =>
            await _db.Categories.AsNoTracking().OrderBy(c => c.Id)
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToListAsync();

        private async Task FillOptions(ItemFormViewModel model)
        {
            model.Categories = await CategoryOptions();
            model.Locations = Locations.All.Select(l => new SelectListItem(l, l)).ToList();
        }
    }
}
