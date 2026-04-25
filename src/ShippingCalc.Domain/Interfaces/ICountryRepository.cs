using ShippingCalc.Domain.Entities;

namespace ShippingCalc.Domain.Interfaces;

public interface ICountryRepository
{
    Task<IEnumerable<Country>> GetAllAsync();
    Task<Country?> GetByIdAsync(int id);
    Task<Country?> GetByCodeAsync(string code);
    Task AddAsync(Country country);
    void Update(Country country);
    void Delete(Country country);
}
