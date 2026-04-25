using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using ShippingCalc.Domain.Entities;
using ShippingCalc.Infrastructure.Data;

namespace ShippingCalc.Infrastructure.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        bool hayPaises = await context.Countries.AnyAsync();
        if (!hayPaises)
        {
            var india = new Country();
            india.Name = "India";
            india.Code = "IN";
            india.IsActive = true;

            var usa = new Country();
            usa.Name = "Estados Unidos";
            usa.Code = "US";
            usa.IsActive = true;

            var uk = new Country();
            uk.Name = "Reino Unido";
            uk.Code = "UK";
            uk.IsActive = true;

            var countries = new List<Country> { india, usa, uk };
            await context.Countries.AddRangeAsync(countries);
            await context.SaveChangesAsync();

            var rateIndia = new ShippingRate();
            rateIndia.CountryId = india.Id;
            rateIndia.RatePerKg = 5.00m;

            var rateUsa = new ShippingRate();
            rateUsa.CountryId = usa.Id;
            rateUsa.RatePerKg = 8.00m;

            var rateUk = new ShippingRate();
            rateUk.CountryId = uk.Id;
            rateUk.RatePerKg = 10.00m;

            await context.ShippingRates.AddRangeAsync(new List<ShippingRate> { rateIndia, rateUsa, rateUk });
            await context.SaveChangesAsync();
        }

        bool hayAdmin = await context.AdminUsers.AnyAsync();
        if (!hayAdmin)
        {
            var admin = new AdminUser();
            admin.Username = "admin";
            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
            admin.Role = "Administrator";
            admin.CreatedAt = DateTime.UtcNow;

            await context.AdminUsers.AddAsync(admin);
            await context.SaveChangesAsync();
        }
    }
}
