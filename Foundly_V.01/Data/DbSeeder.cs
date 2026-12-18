using Foundly_V._01.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Foundly_V._01.Data
{
    // Runs once at startup (see Program.cs):
    //  1. creates the Admin and User roles,
    //  2. creates the admin account from appsettings ("Seed" section),
    //  3. adds a few sample items when the database has none (development only).
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration config, bool addSampleItems)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var db = services.GetRequiredService<AppDbContext>();

            // 1. Roles
            foreach (var role in new[] { Roles.Admin, Roles.User })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Admin account
            var email = config["Seed:AdminEmail"];
            var password = config["Seed:AdminPassword"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException(
                    "Set Seed:AdminEmail and Seed:AdminPassword in appsettings.Development.json (or user-secrets).");

            if (await userManager.FindByEmailAsync(email) is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = "Foundly",
                    LastName = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException("Could not create the admin: " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));

                await userManager.AddToRoleAsync(admin, Roles.Admin);
            }

            // 3. Sample items (same items as the design mock-ups)
            if (addSampleItems && !await db.FoundItems.AnyAsync())
            {
                db.FoundItems.AddRange(SampleItems());
                await db.SaveChangesAsync();
            }
        }

        private static IEnumerable<FoundItem> SampleItems()
        {
            const int electronics = 1, ids = 3, bags = 4, keys = 5;

            FoundItem Item(string name, string desc, int cat, string loc, string date, string img,
                           string office, string phone, string address, bool claimed = false) => new()
            {
                Name = name,
                Description = desc,
                CategoryId = cat,
                Location = loc,
                DateFound = DateOnly.Parse(date),
                ImagePath = "/img/items/" + img,
                Status = claimed ? ItemStatus.Claimed : ItemStatus.Available,
                CreatedAt = DateTime.Parse(date).ToUniversalTime(),
                OfficeName = office,
                ContactPhone = phone,
                RetrievalAddress = address,
                OfficeHours = "Saturday to Thursday, 9:00 am – 5:00 pm",
                ByPhone = true,
                InPerson = true
            };

            const string uniOffice = "Assiut University Security Office";
            const string uniAddress = "Main gate security office, Assiut University, Assiut";
            const string railOffice = "Railway Station Information Office";
            const string railAddress = "Main hall, next to Platform 1, Al-Mahatta Square, Assiut";

            return new[]
            {
                Item("Grey iPhone, no case", "Grey iPhone with a cracked corner on the screen, found on a bench.",
                     electronics, "Assiut Railway Station", "2026-12-06", "grey-iphone.jpg", railOffice, "088 000 0131", railAddress, claimed: true),
                Item("Brown leather headphones", "Over-ear headphones with brown leather cushions.",
                     electronics, "Al-Walidiya", "2026-12-08", "headphones.jpg", "Al-Walidiya Police Point", "088 000 0133", "Al-Walidiya police point, main street, Assiut"),
                Item("Passport, burgundy cover", "Egyptian passport in a burgundy cover, handed in at reception.",
                     ids, "Assiut University Hospital", "2026-12-09", "passport.jpg", "Assiut University Hospital Reception", "088 000 0135", "Main reception, Assiut University Hospital, Assiut"),
                Item("Tan leather wallet", "Tan leather bifold wallet with a few cards inside.",
                     bags, "Downtown Assiut", "2026-12-10", "tan-wallet.jpg", "Foundly Downtown Desk", "088 000 0136", "Gomhoria St, Downtown Assiut"),
                Item("Set of four house keys", "Four keys on a silver ring with a small red tag.",
                     keys, "Al-Mahatta Square", "2026-12-11", "house-keys.jpg", railOffice, "088 000 0137", railAddress, claimed: true),
                Item("Grey canvas backpack", "Grey canvas backpack with notebooks, left near the main gate.",
                     bags, "Assiut University", "2026-12-12", "grey-backpack.jpg", uniOffice, "088 000 0139", uniAddress),
                Item("Black leather wallet", "Black leather wallet found on Platform 1 around 6 pm.",
                     bags, "Assiut Railway Station", "2026-12-13", "black-wallet.jpg", railOffice, "088 000 0142", railAddress),
                Item("Black smartphone, no case", "Black Android smartphone found in the Engineering building.",
                     electronics, "Assiut University", "2026-12-14", "black-smartphone.jpg", uniOffice, "088 000 0141", uniAddress),
            };
        }
    }
}
