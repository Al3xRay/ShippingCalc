using ShippingCalc.Domain.DTOs;

namespace ShippingCalc.Application.Interfaces;

public interface ICountryService
{
    Task<IEnumerable<CountryDto>> GetAllAsync();
    Task<CountryDto?> GetByIdAsync(int id);
    Task<CountryDto> CreateAsync(CountryDto dto);
    Task<CountryDto?> UpdateAsync(int id, CountryDto dto);
    Task<bool> DeleteAsync(int id);
}
