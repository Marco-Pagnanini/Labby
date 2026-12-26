using Microsoft.EntityFrameworkCore;
using Tenant.Model;

namespace Tenant.Infrastructure.Data;

public class TenantDbContext(DbContextOptions<TenantDbContext> options) : DbContext(options)
{
    public const string Schema = "tenant";

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // One phone number belongs to one restaurant only.
        modelBuilder.Entity<Restaurant>().HasIndex(restaurant => restaurant.PhoneNumber).IsUnique();
    }
}
