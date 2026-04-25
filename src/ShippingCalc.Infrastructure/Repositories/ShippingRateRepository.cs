using Microsoft.EntityFrameworkCore;
using ShippingCalc.Domain.Entities;
using ShippingCalc.Domain.Interfaces;
using ShippingCalc.Infrastructure.Data;

namespace ShippingCalc.Infrastructure.Repositories;

public class ShippingRateRepository : IShippingRateRepository
{
    private readonly AppDbContext _context;

    public ShippingRateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ShippingRate?> GetByCountryCodeAsync(string countryCode)
    {
        var rate = await _context.ShippingRates
            .Include(sr => sr.Country)
            .FirstOrDefaultAsync(sr => sr.Country.Code == countryCode.ToUpper() && sr.Country.IsActive);

        return rate;
    }

    public async Task<ShippingRate?> GetByCountryIdAsync(int countryId)
    {
        var rate = await _context.ShippingRates
            .Include(sr => sr.Country)
            .FirstOrDefaultAsync(sr => sr.CountryId == countryId);

        return rate;
    }

    public async Task AddAsync(ShippingRate rate)
    {
        await _context.ShippingRates.AddAsync(rate);
    }

    public void Update(ShippingRate rate)
    {
        rate.UpdatedAt = DateTime.UtcNow;
        _context.ShippingRates.Update(rate);
    }
}
