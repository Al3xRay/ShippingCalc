using Microsoft.EntityFrameworkCore;
using ShippingCalc.Domain.Entities;
using ShippingCalc.Domain.Interfaces;
using ShippingCalc.Infrastructure.Data;

namespace ShippingCalc.Infrastructure.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly AppDbContext _context;

    public CountryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Country>> GetAllAsync()
    {
        var countries = await _context.Countries
            .Include(c => c.ShippingRate)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return countries;
    }

    public async Task<Country?> GetByIdAsync(int id)
    {
        var country = await _context.Countries
            .Include(c => c.ShippingRate)
            .FirstOrDefaultAsync(c => c.Id == id);

        return country;
    }

    public async Task<Country?> GetByCodeAsync(string code)
    {
        var country = await _context.Countries
            .Include(c => c.ShippingRate)
            .FirstOrDefaultAsync(c => c.Code == code.ToUpper() && c.IsActive);

        return country;
    }

    public async Task AddAsync(Country country)
    {
        await _context.Countries.AddAsync(country);
    }

    public void Update(Country country)
    {
        country.UpdatedAt = DateTime.UtcNow;
        _context.Countries.Update(country);
    }

    public void Delete(Country country)
    {
        _context.Countries.Remove(country);
    }
}
