using Foundly_V._01.Data;
using Foundly_V._01.Models;
using Foundly_V._01.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

// EF Core + SQL Server (connection string in appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity with roles. Password rule from the design: at least 8 characters with a number.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Where [Authorize] sends people who are not signed in / not allowed
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// MVC: controllers + views
builder.Services.AddControllersWithViews();

// Saves and deletes item photos in wwwroot/uploads
builder.Services.AddScoped<ImageStorage>();

var app = builder.Build();

// ---------- Database: apply migrations, then seed roles, admin and sample items ----------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await DbSeeder.SeedAsync(scope.ServiceProvider, app.Configuration,
        addSampleItems: app.Environment.IsDevelopment());
}

// ---------- HTTP pipeline ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// A 404 (unknown URL, item that doesn't exist) or 403 shows the Foundly page
// from HomeController.Status instead of the browser's blank error.
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");

app.UseHttpsRedirection();

// Serves files added at runtime (item photos in wwwroot/uploads);
// MapStaticAssets below only knows the files that existed at build time.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // who are you? (must come before UseAuthorization)
app.UseAuthorization();  // are you allowed?

app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
