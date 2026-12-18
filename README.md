# Foundly

A lost-and-found website for Assiut. Admins post the items that were handed in; anyone can browse and search them, and signed-in users see who is holding an item and how to get it back.

Course project · ASP.NET Core MVC (.NET 10) · Entity Framework Core (SQL Server LocalDB) · ASP.NET Core Identity.

## Run it

Requirements: the .NET 10 SDK and SQL Server LocalDB (installed with Visual Studio).

1. Open `Foundly_V.01.slnx` in Visual Studio and press **F5**, or run `dotnet run --project Foundly_V.01`.
2. On the first start the app creates the database `FoundlyDb`, the roles **Admin** and **User**, the admin account, 7 categories and 8 sample items. Nothing else to set up.
3. Log in as the admin with `admin@foundly.eg`. The password is `Seed:AdminPassword` in `Foundly_V.01/appsettings.Development.json`. Change it there before the first run to use your own (the admin is created only once).

Every account created on the Register page gets the **User** role.

## What each role can do

| | Visitor | User | Admin |
|---|---|---|---|
| Homepage (`/`) | Landing page | "Welcome back" homepage | Redirected to the dashboard |
| Browse and search items | ✓ | ✓ | ✓ |
| See who holds an item and how to collect it | – | ✓ | ✓ |
| Dashboard, add, edit, delete, mark as claimed | – | – | ✓ |

Admin pages are protected on the server with `[Authorize(Roles = "Admin")]`: a User gets *Access denied*, a visitor is sent to Login.

## Project layout

```
Foundly_V.01/
  Controllers/   Home, Items (public), Account, Admin
  Data/          AppDbContext, DbSeeder, Migrations
  Models/        FoundItem, Category, ApplicationUser, ...
  ViewModels/    form and page models with validation rules
  Views/         Razor views built from the Claude Design pages
  wwwroot/       foundly.css (design system), site.css, site.js, images
Claude Design UI-UX/   the original designs
docs/ARCHITECTURE.md   architecture, routes, flows, JS features, test checklist
```

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the full guide.
