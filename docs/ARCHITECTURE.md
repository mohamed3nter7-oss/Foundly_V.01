# Foundly — Architecture & Implementation Guide

Foundly is a lost-and-found website for Assiut. Admins post the items that were handed in, and anyone can browse and search them, so they no longer get lost in Facebook groups.

**Stack:** ASP.NET Core MVC (.NET 10) · Entity Framework Core (SQL Server LocalDB) · ASP.NET Core Identity · Foundly design CSS (from Claude Design) · vanilla JavaScript.

**Design rule:** keep it simple. We use one project, no repository layer and no API project. Controllers talk to `AppDbContext` directly.

---

## 1. Requirements checklist (from the course PDF)

| Requirement | How Foundly meets it |
|---|---|
| ASP.NET Core **MVC** | Controllers + Views (the Razor Pages template was converted in step 1) |
| Login / Register with Identity | `AccountController` uses `UserManager` / `SignInManager` |
| Roles Admin & User | Seeded at startup; every new registration gets **User** |
| Seed one Admin | `DbSeeder` creates the admin from `appsettings` |
| `[Authorize]`, `[Authorize(Roles="Admin")]`, `User.IsInRole("Admin")` | `[Authorize(Roles="Admin")]` on `AdminController`, `[Authorize]` on `Account.Logout`, `User.IsInRole` in `HomeController.Index`, the `_Nav` navbar and the item page's Edit button |
| Role-tailored homepage | `/` shows the public landing page, the **User homepage**, or redirects an Admin to the **Admin dashboard** |
| Full CRUD for Admin | `AdminController`: Create, Read, Update, Delete for `FoundItem` |
| User can only view | `ItemsController` is read-only |
| Consistent CSS | The design system's `foundly.css` (tokens + `fd-*` components) on every page, plus page styles in `site.css` |
| ≥ 2 JS features | 8 features, see §6: form validation, live search, load more, delete and status change without reload, photo preview, carousel, … |

---

## 2. Architecture

A classic layered MVC monolith:

```mermaid
flowchart LR
    B[Browser<br/>Razor views + site.js] -->|HTTP / fetch| C[Controllers]
    C --> VM[ViewModels]
    C --> D[(AppDbContext<br/>EF Core)]
    C --> I[Identity<br/>UserManager / SignInManager]
    C --> S[ImageStorage<br/>saves photos to wwwroot/uploads]
    D --> DB[(SQL Server LocalDB)]
    I --> D
```

| Layer | Responsibility |
|---|---|
| **Views** (`Views/`) | Razor HTML that matches the Claude Design pages. No business logic. |
| **Controllers** (`Controllers/`) | Handle requests, check roles, query `AppDbContext` and return views or JSON. |
| **ViewModels** (`ViewModels/`) | Form and page shapes (validation attributes live here). |
| **Models** (`Models/`) | EF Core entities = database tables. |
| **Data** (`Data/`) | `AppDbContext`, migrations and the seeder. |
| **Services** (`Services/`) | Only `ImageStorage`, because file handling is shared by Create, Edit and Delete. |

### Folder structure

```
Foundly_V.01/
├── Controllers/
│   ├── HomeController.cs        // landing page / User homepage / Admin redirect, error pages
│   ├── ItemsController.cs       // Browse, Search (partial), Details: read-only
│   ├── AccountController.cs     // Register, Login, Logout, AccessDenied, ForgotPassword
│   └── AdminController.cs       // [Authorize(Roles="Admin")] dashboard + CRUD
├── Data/
│   ├── AppDbContext.cs          // + 7 seeded categories
│   ├── DbSeeder.cs              // roles, admin account, sample items
│   └── Migrations/
├── Models/                      // ApplicationUser, FoundItem, Category, ItemStatus, Roles
├── ViewModels/                  // Login, Register, ForgotPassword, ItemForm, Dashboard,
│                                // ManageItems, Home, Browse, ItemDetails
├── Services/
│   └── ImageStorage.cs          // checks, saves and deletes item photos
├── Helpers/
│   ├── Locations.cs             // fixed list of Assiut places for dropdowns
│   ├── Offices.cs               // "Fill from a saved office" list
│   ├── Format.cs                // dates, initials, tel: links
│   └── Icons.cs                 // the design's SVG icons
├── Views/
│   ├── Shared/  _Layout, _AdminLayout, _AuthLayout, _Nav, _Footer, _ItemCard, _CategoryTiles,
│   │            _StatusBadge, _QuickRail, _HeroSearch, _FormErrors, _PasswordReveal, Error
│   ├── Home/    Index (public), UserHome, Status (404 / other errors)
│   ├── Items/   Index (Browse), _BrowseResults, Details
│   ├── Account/ Login, Register, ForgotPassword, AccessDenied
│   └── Admin/   Index (Dashboard), Items (Manage), Create, Edit, _ItemForm
├── wwwroot/
│   ├── css/foundly.css          // design system from Claude Design
│   ├── css/site.css             // page styles
│   ├── js/site.js               // all JavaScript features (§6)
│   ├── fonts/, img/             // design fonts, logos, photos, placeholder
│   ├── lib/                     // jQuery + validation (client-side form errors)
│   └── uploads/                 // item photos (git-ignored)
├── appsettings.json             // connection string
├── appsettings.Development.json // admin seed account (dev only)
└── Program.cs
```

---

## 3. Data model

```mermaid
erDiagram
    CATEGORY ||--o{ FOUND_ITEM : has
    CATEGORY { int Id PK  string Name }
    FOUND_ITEM {
        int Id PK
        string Name
        string Description
        int CategoryId FK
        string Location
        date DateFound
        string ImagePath "nullable"
        int Status "0 Available, 1 Claimed"
        datetime CreatedAt
        string OfficeName
        string ContactPerson "nullable"
        string ContactPhone
        string RetrievalAddress
        string OfficeHours "nullable"
        bool ByPhone
        bool InPerson
        bool ByWhatsApp
    }
    ASPNET_USERS { string Id PK  string Email  string FirstName  string LastName  string PhoneNumber }
```

Identity adds its own tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, ...). We don't link users to items, so nothing beyond the PDF is needed.

```csharp
// Models/FoundItem.cs
public class FoundItem
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(1000)] public string Description { get; set; } = "";
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [Required, StringLength(100)] public string Location { get; set; } = "";
    public DateOnly DateFound { get; set; }
    public string? ImagePath { get; set; }              // "/uploads/xxxx.jpg" or null → placeholder
    public ItemStatus Status { get; set; } = ItemStatus.Available;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Contact & retrieval (shown on the Details page)
    [Required, StringLength(150)] public string OfficeName { get; set; } = "";
    [StringLength(100)] public string? ContactPerson { get; set; }
    [Required, Phone] public string ContactPhone { get; set; } = "";
    [Required, StringLength(300)] public string RetrievalAddress { get; set; } = "";
    [StringLength(150)] public string? OfficeHours { get; set; }
    public bool ByPhone { get; set; }
    public bool InPerson { get; set; }
    public bool ByWhatsApp { get; set; }

    public string Reference => $"FND-{Id:D4}";          // not mapped (read-only, computed)
}

public enum ItemStatus { Available = 0, Claimed = 1 }

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Name { get; set; } = "";
    public List<FoundItem> Items { get; set; } = new();
}

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(50)] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] public string LastName { get; set; } = "";
}

public static class Roles { public const string Admin = "Admin"; public const string User = "User"; }
```

**Seeded categories** (from the design): Electronics, Personal Belongings, IDs & Documents, Bags & Wallets, Keys, Accessories, Other.
**Locations** are a fixed string list in `Helpers/Locations.cs`: Assiut University, Assiut Railway Station, Downtown Assiut, Al-Mahatta Square, Assiut University Hospital, Al-Walidiya, Public park, Shopping area.

```csharp
// Data/AppDbContext.cs
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<FoundItem> FoundItems => Set<FoundItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);                        // required for Identity tables
        b.Entity<FoundItem>().Ignore(i => i.Reference);
        b.Entity<FoundItem>().HasOne(i => i.Category).WithMany(c => c.Items)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Personal Belongings" },
            new Category { Id = 3, Name = "IDs & Documents" },
            new Category { Id = 4, Name = "Bags & Wallets" },
            new Category { Id = 5, Name = "Keys" },
            new Category { Id = 6, Name = "Accessories" },
            new Category { Id = 7, Name = "Other" });
    }
}
```

---

## 4. Pages, routes and access

Each design file in `Claude Design UI-UX/` maps to one action and one view.

| Design file | URL | Controller.Action | Access |
|---|---|---|---|
| `Main.dc.html` | `/` | `Home.Index` (not signed in) | Public |
| `UserHome.dc.html` | `/` | `Home.Index` → `UserHome` view | Signed in, role User (an Admin is redirected to `/Admin`) |
| `AdminDashboard.dc.html` | `/Admin` | `Admin.Index` | `[Authorize(Roles="Admin")]` |
| `Browse.dc.html` | `/Items?q=&categoryId=&location=&date=&status=&sort=&page=` | `Items.Index` | Public |
| *(partial for live search)* | `/Items/Search?...` | `Items.Search` → `_BrowseResults` | Public |
| `ItemDetails.dc.html` | `/Items/Details/5` | `Items.Details` | Public; **contact & retrieval block only when signed in** |
| `Login.dc.html` | `/Account/Login` | `Account.Login` GET/POST | Anonymous |
| `Register.dc.html` | `/Account/Register` | `Account.Register` GET/POST | Anonymous |
| `ForgotPassword.dc.html` | `/Account/ForgotPassword` | `Account.ForgotPassword` | Anonymous (see §7) |
| — | `/Account/Logout` | `Account.Logout` POST | `[Authorize]` |
| `ManageItems.dc.html` | `/Admin/Items` | `Admin.Items` | Admin |
| `AddItem.dc.html` | `/Admin/Create` | `Admin.Create` GET/POST | Admin |
| `EditItem.dc.html` | `/Admin/Edit/5` | `Admin.Edit` GET/POST | Admin |
| delete dialog | `/Admin/Delete/5` | `Admin.Delete` POST → JSON | Admin |
| status badge click | `/Admin/ToggleStatus/5` | `Admin.ToggleStatus` POST → JSON | Admin |

**Role-tailored homepage** (`HomeController.Index`):

```csharp
public IActionResult Index()
{
    if (User.IsInRole(Roles.Admin)) return RedirectToAction("Index", "Admin");
    if (User.Identity?.IsAuthenticated == true) return View("UserHome", BuildUserHome());
    return View();                                       // public landing page
}
```

**Why can anonymous visitors browse?** The design puts Browse and Details in the public site, and someone who lost a wallet should find it fast. Showing the holder's **contact & retrieval details only to signed-in users** gives the User role a real purpose. In `Details.cshtml`, wrap them in `@if (User.Identity!.IsAuthenticated)`. If your instructor wants every page protected, put `[Authorize]` on `ItemsController`; nothing else changes.

**Navigation** in `_Layout.cshtml` uses `User.IsInRole("Admin")` to show the *Dashboard* link, and `SignInManager.IsSignedIn(User)` to swap *Login / Create Account* for the user's avatar and *Log out*.

---

## 5. Key flows

### Register → User role
1. `RegisterViewModel` validates FirstName, LastName, Email, Phone (`^01[0-9]{9}$`), Password (≥ 8 chars with a digit) and ConfirmPassword (`[Compare]`).
2. `userManager.CreateAsync(user, password)` with `UserName = Email`.
3. `userManager.AddToRoleAsync(user, Roles.User)`, the default role for everyone.
4. `signInManager.SignInAsync(user, isPersistent: false)` → redirect to `/`.

### Login / Logout
`signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: true)` handles login. Logout is a POST with an anti-forgery token.

### Admin seeding (`Data/DbSeeder.cs`, runs once at startup)

```csharp
public static async Task SeedAsync(IServiceProvider sp, IConfiguration config)
{
    var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
    var users = sp.GetRequiredService<UserManager<ApplicationUser>>();

    foreach (var r in new[] { Roles.Admin, Roles.User })
        if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

    var email = config["Seed:AdminEmail"]!;
    if (await users.FindByEmailAsync(email) is null)
    {
        var admin = new ApplicationUser { UserName = email, Email = email,
            FirstName = "Foundly", LastName = "Admin", EmailConfirmed = true };
        await users.CreateAsync(admin, config["Seed:AdminPassword"]!);
        await users.AddToRoleAsync(admin, Roles.Admin);
    }
}
```

`Seed:AdminEmail` and `Seed:AdminPassword` live in `appsettings.Development.json`. That is a **development-only** password for your local database. For a real deployment, set them with user-secrets or environment variables instead. The real `DbSeeder` also seeds 8 sample items from the design when the table is empty (Development only).

### Create / Edit item (Admin)
- `ItemFormViewModel` holds the item fields, `IFormFile? Photo`, and dropdown lists (`Categories`, `Locations`).
- POST: `ModelState.IsValid` → `ImageStorage.SaveAsync(photo)` (checks .jpg/.png/.webp ≤ 5 MB and saves it as `wwwroot/uploads/{Guid}.ext`) → `db.Add` / update → `SaveChangesAsync` → redirect to `/Admin/Items` with a `TempData` success message.
- On Edit, a new photo replaces the old file, and `ImageStorage.Delete(oldPath)` removes it.
- Create and Edit share one `_ItemForm.cshtml` partial.

### Delete / mark as claimed (Admin, no page reload)
- `[HttpPost, ValidateAntiForgeryToken]` actions return `Json(new { ok = true })`.
- JS sends the token in the `RequestVerificationToken` header (the default header name, so nothing to configure).

### Browse & search
`Items.Index` and `Items.Search` share one private method `LoadResults(BrowseViewModel)`. It applies `Name/Description/Location Contains q`, `CategoryId`, `Location`, date range, `Status`, orders by `DateFound` (newest or oldest first) and takes 12 per page, with `.Include(i => i.Category)`.

### Dashboard numbers
Total, Available and Claimed are `CountAsync` calls. *Added this week* counts `CreatedAt >= today − 7 days`. *Recently added* is the 5 newest items.

---

## 6. JavaScript features (`wwwroot/js/site.js`)

| # | Feature | Where | How |
|---|---|---|---|
| 1 | **Form validation** | Register, Login, Add/Edit item | DataAnnotations + `_ValidationScriptsPartial` (jQuery unobtrusive) show errors instantly; `site.js` adds the photo check and "at least one contact method". The server checks everything again. |
| 2 | **Delete without reload** | Manage Items | The confirm dialog calls `fetch('/Admin/Delete/'+id, {method:'POST'})` with the anti-forgery token header; the row fades out, counts update, a toast confirms. |
| 3 | **Status toggle** | Manage Items | Clicking a status badge POSTs to `/Admin/ToggleStatus/id` and updates the badge in place. |
| 4 | **Photo preview + drag and drop** | Add/Edit item | `URL.createObjectURL(file)` shows the photo before upload; type and size are checked first. |
| 5 | **Fill from a saved office** | Add/Edit item | Picking an office fills the four contact fields. |
| 6 | **Live search** | Browse | Typing (300 ms pause) or changing a filter calls `/Items/Search?…` and swaps in `_BrowseResults`; filter chips and "Clear filters" work the same way; the URL is kept in sync with `history.replaceState`. Without JS it is a normal GET form. |
| 7 | **Load more** | Browse | Fetches the next 12 results and appends the cards. |
| 8 | **"Just found" carousel** | Landing page | Previous / next switch between the 6 newest available items (data in `data-slides`). |
| + | Small extras | All | Password show/hide, mobile menu, toasts, auto-submitting admin filters. |

The PDF asks for two features; 1 (validation) and 6 (dynamic update without reload) are the clearest ones to demo.

---

## 7. Styling & UI

- `wwwroot/css/foundly.css` is the design system's own CSS (tokens as CSS variables + `fd-*` components), copied from `Claude Design UI-UX/assets/`. `site.css` holds only page-specific additions.
- Fonts are in `wwwroot/fonts`, images in `wwwroot/img` (logos, hero photos, sample item photos in `img/items`).
- Build the views by copying the **static HTML/CSS** of each `.dc.html` page. Ignore its React runtime (`_runtime/`, `class Component extends DCLogic`): Razor + `site.js` replace it.
- Three layouts: `_Layout` (navbar + footer: homepages, Browse, Details, error pages), `_AuthLayout` (photo panel + form: Login, Register, Forgot password, Access denied) and `_AdminLayout` (sidebar: Dashboard, Manage Items, Add New Item, View public site; a compact top bar on phones).
- Reusable partials: `_ItemCard` (image, category, status badge, name, location, date, "View details"), `_BrowseResults` (count, chips, cards, empty state, "Load more"), `_Nav`, `_Footer`, `_CategoryTiles`.
- **Forgot password:** sending email is out of scope. Keep the page from the design but have it show "Contact the Foundly office to reset your password." (Identity's token flow can be added later.)

**Simplified or cut from the design to keep the project small:** the dashboard's "Recent activity" feed (would need an audit table; it shows *Items by category* instead), extra photo thumbnails on the item page (one photo per item), and the footer's social links. Manage Items shows all items without paging.

---

## 8. Implementation steps (5 steps)

Each step ends with a working build. Commit and push after every step.

| Step | What | Status |
|---|---|---|
| **1. Foundation** | Razor Pages → MVC, EF Core + SQL Server LocalDB, Identity with roles, models, `AppDbContext`, `DbSeeder`, first migration | ✅ Done |
| **2. Accounts** | `AccountController`: Register (gets the User role), Login, Logout, AccessDenied, ForgotPassword + view models and validation | ✅ Done |
| **3. Admin** | `AdminController` (`[Authorize(Roles="Admin")]`): Dashboard, Manage Items, Create/Edit with photo upload (`ImageStorage`), AJAX delete and status toggle | ✅ Done |
| **4. Public & User pages** | Role-tailored `Home.Index` (landing / User homepage / redirect Admin), `ItemsController` Browse with filters, live-search partial, Details (contact block only when signed in) | ✅ Done |
| **5. Design & polish** | Error pages, phone layouts, cleanup, full test checklist (§10) on a fresh database | ✅ Done |

### Running the project

1. Install the EF Core CLI once: `dotnet tool install --global dotnet-ef --version 10.0.16`
2. Run the app (F5 in Visual Studio, or `dotnet run`). On startup it applies migrations, creates the database `FoundlyDb` on `(localdb)\mssqllocaldb`, and seeds the roles, the admin account, the 7 categories and 8 sample items (sample items in Development only).
3. Admin login: `admin@foundly.eg`, with the password in `appsettings.Development.json` → `Seed:AdminPassword`. Change it there **before the first run** if you want your own (the admin is only created once).

After you change a model: `dotnet ef migrations add <Name> -o Data/Migrations`, then run the app (it migrates automatically) or `dotnet ef database update`.

### What Step 1 changed
- Moved `Pages/*` into `Views/` (`Home/Index`, `Home/Privacy`, `Shared/_Layout`, `Shared/Error`), removed the `PageModel` classes, and added `HomeController` + `ErrorViewModel`.
- `Program.cs`: `AddControllersWithViews()` + `MapControllerRoute(...)`, EF Core, Identity, cookie paths, `UseAuthentication()`, `UseStaticFiles()` for runtime uploads, migrate + seed at startup.
- Packages (all 10.0.16): `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`.
- Copied the design's CSS (`wwwroot/css/foundly.css`), fonts (`wwwroot/fonts`) and images (`wwwroot/img`) from `Claude Design UI-UX/assets/` with readable names.
- `wwwroot/uploads/` is git-ignored (kept with a `.gitkeep`).

### What Step 2 changed
- `Controllers/AccountController.cs`: Register (creates the user, adds the **User** role, signs in), Login (`PasswordSignInAsync` with lockout, only local `returnUrl`s), Logout (POST + anti-forgery), ForgotPassword (no email: tells the user to contact an admin), AccessDenied.
- `ViewModels/`: `LoginViewModel`, `RegisterViewModel` (Egyptian phone regex, password ≥ 8 with a digit, `[Compare]` confirm), `ForgotPasswordViewModel`.
- `Views/Shared/_AuthLayout.cshtml`: the design's split-screen layout (photo panel + form). `_FormErrors` shows form-level errors as the design's red alert; `_PasswordReveal` is the eye button.
- `Views/Account/`: Login, Register, ForgotPassword, AccessDenied built from the design markup.
- `wwwroot/css/site.css`: auth page styles, and rules that make ASP.NET validation classes (`input-validation-error`, `field-validation-error`) look like the design's `fd-field--invalid` / `fd-error`.
- `wwwroot/js/site.js`: password show/hide toggle. Client-side validation comes from `_ValidationScriptsPartial` (jQuery unobtrusive), which is **JS feature #1**.
- `Views/Shared/_LoginPartial.cshtml`: temporary Login / Log out links in the template navbar until Step 4 replaces it.

### What Step 3 changed
- `Controllers/AdminController.cs` (`[Authorize(Roles = Roles.Admin)]` on the class):
  - `Index`: dashboard counts (total / available / claimed / added this week), 5 newest items, items per category.
  - `Items`: Manage Items with search (name, description or reference like `#FND-0007`), category and status filters in the URL.
  - `Create` / `Edit`: GET shows the form, POST validates, saves the photo and redirects with a `TempData["Toast"]` message.
  - `Delete` / `ToggleStatus`: POST with anti-forgery token, return JSON for `site.js`.
- `Services/ImageStorage.cs`: checks the photo (JPG/PNG/WebP, ≤ 5 MB), saves it as `wwwroot/uploads/{guid}.ext`, deletes it on replace/remove/delete. Seeded `/img/items` photos are never deleted.
- `ViewModels/`: `ItemFormViewModel` (all form rules; `IValidatableObject` for "at least one contact method" and "date not in the future"; `FromEntity` / `ApplyTo` mapping), `DashboardViewModel`, `ManageItemsViewModel`.
- `Helpers/Offices.cs` (the "Fill from a saved office" list), `Helpers/Format.cs` (dates like "13 Dec 2026", initials).
- `Views/Shared/_AdminLayout.cshtml` (sidebar, logout, toast), `_StatusBadge.cshtml`, `Views/Admin/` (Index, Items + delete dialog, Create, Edit, shared `_ItemForm`).
- `wwwroot/js/site.js`: **JS feature #3** delete without reload, **#4** status toggle, **#5** photo preview + drag and drop, plus "fill from saved office" and auto-submitting filters.
- `FoundItem.ImageUrl` (not stored) returns the photo or `/img/item-placeholder.svg`.
- Changed from the design: the dashboard's "Recent activity" panel shows **Items by category** instead (no audit table needed); Manage Items shows all results with no paging.

### What Step 4 changed
- `Controllers/HomeController.cs`: `Index` gives each role its own homepage. Admin → redirected to `/Admin`; signed-in User → `Views/Home/UserHome.cshtml` ("Welcome back, Sara", today's count, quick access); visitor → `Views/Home/Index.cshtml` (landing page). The template's Privacy page was removed.
- `Controllers/ItemsController.cs` (public):
  - `Index`: Browse with search (name, description, location), category, location, date (today / 7 / 30 days), status, sort, 12 per page.
  - `Search`: same filters, returns only `_BrowseResults` for live search and "Load more".
  - `Details`: the item, 3 similar items; who holds it and how to get it back only for signed-in accounts, otherwise a "Sign in to see…" box with a return link. Admins also get an **Edit item** button (`User.IsInRole`).
- `ViewModels/`: `HomeViewModel`, `BrowseViewModel`, `ItemDetailsViewModel`.
- `Views/Shared/_Layout.cshtml` is now the design shell (fonts, `foundly.css`, footer). New partials: `_Nav` (role-aware navbar + mobile menu), `_Footer`, `_ItemCard`, `_CategoryTiles`, `_QuickRail`, `_HeroSearch`. `_LoginPartial` and the template CSS were removed; `Error` uses the design.
- `Helpers/Icons.cs`: the design's SVG icons as `@Icons.Pin()` etc. `Helpers/Format.cs`: long dates and `tel:` links.
- `wwwroot/js/site.js`: **JS feature #6** live search (results update while typing, filters and chips without reload, URL kept in sync), **#7** "Load more" without reload, **#8** "Just found" carousel on the landing page, plus the mobile menu.
- Changed from the design: item photos are a single image (no extra thumbnails); the details page has no "Sample details" note; the "Follow" social links were left out of the footer.

### What Step 5 changed
- Error pages in the design: `UseStatusCodePagesWithReExecute` sends 404s (unknown URL, deleted item) and other error codes to `Home/Status`.
- Phones: the admin sidebar becomes a compact top bar; spacing fix on the login/register photo panel.
- Removed the unused Bootstrap library from `wwwroot/lib` (the pages use the Foundly design CSS only).
- Docs: this file brought up to date, and a `README.md` with how to run the project.
- Ran the full checklist (§10) against a brand-new database: all items pass.

---

## 9. Suggested team split (2 students)

| Student A: *Identity & Admin* | Student B: *Public site & UI* |
|---|---|
| MVC conversion, packages, `Program.cs` | `site.css` from tokens, `_Layout`, fonts/images |
| `AppDbContext`, models, migration, seeder | `_ItemCard`, `_BrowseResults` partials |
| `AccountController` + Login/Register views + validation | `HomeController` (landing + UserHome) |
| `AdminController` CRUD + `ImageStorage` | `ItemsController` Browse/Details + filters |
| Delete & status toggle without reload (JS #2, #3) | Live search and load more (JS #6, #7), carousel (JS #8) |
| `_AdminLayout`, Dashboard, Manage, Add/Edit views | Details page contact block, Forgot password, AccessDenied |

Agree on the models and `_ItemCard` on day one, since both halves depend on them. Each student should be able to explain the whole request flow: **route → controller → EF query → view model → Razor view**.

---

## 10. Quick test checklist

- [x] App starts and creates the DB, the 7 categories, both roles and the admin.
- [x] A new registration lands on the **User homepage** and has role User.
- [x] A User opening `/Admin` or `/Admin/Create` gets **Access denied** (server-side, not just a hidden link).
- [x] An anonymous visitor opening `/Admin` is redirected to Login.
- [x] Admin can create (with and without a photo), edit, toggle status, and delete without reload.
- [x] Browse filters update live as you type, and the empty state appears when nothing matches.
- [x] Details hides the contact block when signed out and shows it when signed in.
- [x] Invalid forms show errors client-side *and* server-side (try with JS disabled).
