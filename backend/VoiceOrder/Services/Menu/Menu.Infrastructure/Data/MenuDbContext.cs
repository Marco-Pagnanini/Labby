using Menu.Application.Abstractions;
using Menu.Model;
using Microsoft.EntityFrameworkCore;

namespace Menu.Infrastructure.Data;

public class MenuDbContext(DbContextOptions<MenuDbContext> options, ICurrentTenant currentTenant) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Extra> Extras => Set<Extra>();

    private Guid TenantId => currentTenant.Id;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("menu");

        // The query filters: every read, update and delete sees only the restaurant of the call.
        modelBuilder.Entity<Category>().HasQueryFilter(category => category.TenantId == TenantId);

        modelBuilder.Entity<Dish>(dish =>
        {
            dish.HasQueryFilter(d => d.TenantId == TenantId);
            dish.Property(d => d.Price).HasPrecision(10, 2);
            dish.PrimitiveCollection(d => d.Allergens).ElementType().HasConversion<string>();

            // The two columns together: a dish and its category always belong to the same restaurant.
            dish.HasOne<Category>().WithMany()
                .HasForeignKey(d => new { d.TenantId, d.CategoryId })
                .HasPrincipalKey(c => new { c.TenantId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Extra>(extra =>
        {
            extra.HasQueryFilter(e => e.TenantId == TenantId);
            extra.Property(e => e.Price).HasPrecision(10, 2);
            extra.PrimitiveCollection(e => e.Allergens).ElementType().HasConversion<string>();
            extra.HasOne<Category>().WithMany()
                .HasForeignKey(e => new { e.TenantId, e.CategoryId })
                .HasPrincipalKey(c => new { c.TenantId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
