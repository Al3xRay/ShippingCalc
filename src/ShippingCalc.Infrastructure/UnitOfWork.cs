using ShippingCalc.Domain.Interfaces;
using ShippingCalc.Infrastructure.Data;
using ShippingCalc.Infrastructure.Repositories;

namespace ShippingCalc.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    private ICountryRepository _countries;
    private IShippingRateRepository _shippingRates;
    private IAdminUserRepository _adminUsers;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public ICountryRepository Countries
    {
        get
        {
            if (_countries == null)
                _countries = new CountryRepository(_context);
            return _countries;
        }
    }

    public IShippingRateRepository ShippingRates
    {
        get
        {
            if (_shippingRates == null)
                _shippingRates = new ShippingRateRepository(_context);
            return _shippingRates;
        }
    }

    public IAdminUserRepository AdminUsers
    {
        get
        {
            if (_adminUsers == null)
                _adminUsers = new AdminUserRepository(_context);
            return _adminUsers;
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
