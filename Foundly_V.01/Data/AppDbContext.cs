using Foundly_V._01.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Foundly_V._01.Data
{
    // IdentityDbContext adds the AspNetUsers / AspNetRoles / ... tables.
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<FoundItem> FoundItems => Set<FoundItem>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // required for the Identity tables

            builder.Entity<FoundItem>().Ignore(i => i.Reference);
            builder.Entity<FoundItem>().Ignore(i => i.ImageUrl);

            // A category can't be deleted while items still use it
            builder.Entity<FoundItem>()
                .HasOne(i => i.Category)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Personal Belongings" },
                new Category { Id = 3, Name = "IDs & Documents" },
                new Category { Id = 4, Name = "Bags & Wallets" },
                new Category { Id = 5, Name = "Keys" },
                new Category { Id = 6, Name = "Accessories" },
                new Category { Id = 7, Name = "Other" });
        }
    }
}
