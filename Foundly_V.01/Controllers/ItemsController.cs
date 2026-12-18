using Foundly_V._01.Data;
using Foundly_V._01.Models;
using Foundly_V._01.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Foundly_V._01.Controllers
{
    // The public side: anyone can browse and search found items.
    // Who is holding an item and how to get it back is only shown to signed-in accounts
    // (see ItemDetailsViewModel.CanSeeContact).
    public class ItemsController : Controller
    {
        private readonly AppDbContext _db;

        public ItemsController(AppDbContext db)
        {
            _db = db;
        }

        // GET /Items?q=wallet&categoryId=4&location=...&date=7&status=Available&sort=old
        public async Task<IActionResult> Index(BrowseViewModel filter)
        {
            await LoadResults(filter);
            return View(filter);
        }

        // GET /Items/Search?...  — same filters as Index, but returns only the results part.
        // site.js calls this while the user types, and for "Load more items".
        public async Task<IActionResult> Search(BrowseViewModel filter)
        {
            await LoadResults(filter);
            return PartialView("_BrowseResults", filter);
        }

        // GET /Items/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.FoundItems
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            var similar = await _db.FoundItems
                .Include(i => i.Category)
                .Where(i => i.CategoryId == item.CategoryId && i.Id != item.Id)
                .OrderBy(i => i.Status)
                .ThenByDescending(i => i.DateFound)
                .Take(3)
                .ToListAsync();

            return View(new ItemDetailsViewModel
            {
                Item = item,
                SimilarItems = similar,
                CanSeeContact = User.Identity?.IsAuthenticated == true
            });
        }

        // Applies the filters, sorting and paging, and fills filter.Items / TotalCount.
        private async Task LoadResults(BrowseViewModel filter)
        {
            var query = _db.FoundItems.Include(i => i.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Q))
            {
                var q = filter.Q.Trim();
                query = query.Where(i => i.Name.Contains(q) || i.Description.Contains(q) || i.Location.Contains(q));
            }
            if (filter.CategoryId != null)
                query = query.Where(i => i.CategoryId == filter.CategoryId);
            if (!string.IsNullOrEmpty(filter.Location))
                query = query.Where(i => i.Location == filter.Location);
            if (filter.Status != null)
                query = query.Where(i => i.Status == filter.Status);

            var today = DateOnly.FromDateTime(DateTime.Today);
            query = filter.Date switch
            {
                "today" => query.Where(i => i.DateFound == today),
                "7" => query.Where(i => i.DateFound > today.AddDays(-7)),
                "30" => query.Where(i => i.DateFound > today.AddDays(-30)),
                _ => query
            };

            query = filter.Sort == "old"
                ? query.OrderBy(i => i.DateFound).ThenBy(i => i.Id)
                : query.OrderByDescending(i => i.DateFound).ThenByDescending(i => i.Id);

            filter.Categories = await _db.Categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToListAsync();

            if (filter.Page < 1) filter.Page = 1;
            filter.TotalCount = await query.CountAsync();
            filter.Items = await query
                .Skip((filter.Page - 1) * BrowseViewModel.PageSize)
                .Take(BrowseViewModel.PageSize)
                .ToListAsync();
        }
    }
}
