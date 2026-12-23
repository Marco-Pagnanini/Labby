using Menu.Model;
using Microsoft.EntityFrameworkCore;

namespace Menu.Infrastructure.Data;

public class MenuDbContext(DbContextOptions<MenuDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Extra> Extras => Set<Extra>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("menu");

        modelBuilder.Entity<Dish>(dish =>
        {
            dish.Property(d => d.Price).HasPrecision(10, 2);
            dish.PrimitiveCollection(d => d.Allergens).ElementType().HasConversion<string>();
            dish.HasOne<Category>().WithMany().HasForeignKey(d => d.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Extra>(extra =>
        {
            extra.Property(e => e.Price).HasPrecision(10, 2);
            extra.PrimitiveCollection(e => e.Allergens).ElementType().HasConversion<string>();
            extra.HasOne<Category>().WithMany().HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
