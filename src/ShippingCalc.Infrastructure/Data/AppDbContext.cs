using Microsoft.EntityFrameworkCore;
using ShippingCalc.Domain.Entities;
using ShippingCalc.Infrastructure.Data.Configurations;

namespace ShippingCalc.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Country> Countries { get; set; }
    public DbSet<ShippingRate> ShippingRates { get; set; }
    public DbSet<AdminUser> AdminUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new CountryConfiguration());
        modelBuilder.ApplyConfiguration(new ShippingRateConfiguration());
        modelBuilder.ApplyConfiguration(new AdminUserConfiguration());
    }
}
