namespace ShippingCalc.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICountryRepository Countries { get; }
    IShippingRateRepository ShippingRates { get; }
    IAdminUserRepository AdminUsers { get; }

    Task<int> SaveChangesAsync();
}
