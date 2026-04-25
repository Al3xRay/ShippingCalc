using ShippingCalc.Domain.Entities;

namespace ShippingCalc.Domain.Interfaces;

public interface IShippingRateRepository
{
    Task<ShippingRate?> GetByCountryCodeAsync(string countryCode);
    Task<ShippingRate?> GetByCountryIdAsync(int countryId);
    Task AddAsync(ShippingRate rate);
    void Update(ShippingRate rate);
}
