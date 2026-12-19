using Meleh.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Meleh.API.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Building> Buildings => Set<Building>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasIndex(c => c.NormalizedName).IsUnique();
            modelBuilder.Entity<Building>()
                .HasOne(b => b.Category).WithMany(c => c.Buildings)
                .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
