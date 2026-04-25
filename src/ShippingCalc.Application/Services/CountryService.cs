using ShippingCalc.Application.Interfaces;
using ShippingCalc.Domain.DTOs;
using ShippingCalc.Domain.Entities;
using ShippingCalc.Domain.Interfaces;

namespace ShippingCalc.Application.Services;

public class CountryService : ICountryService
{
    private readonly IUnitOfWork _uow;

    public CountryService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<CountryDto>> GetAllAsync()
    {
        var countries = await _uow.Countries.GetAllAsync();
        var lista = new List<CountryDto>();
        foreach (var c in countries)
        {
            lista.Add(MapToDto(c));
        }
        return lista;
    }

    public async Task<CountryDto?> GetByIdAsync(int id)
    {
        var country = await _uow.Countries.GetByIdAsync(id);
        if (country == null)
            return null;

        return MapToDto(country);
    }

    public async Task<CountryDto> CreateAsync(CountryDto dto)
    {
        var country = new Country();
        country.Name = dto.Name.Trim();
        country.Code = dto.Code.ToUpper().Trim();
        country.IsActive = dto.IsActive;
        country.CreatedAt = DateTime.UtcNow;
        country.UpdatedAt = DateTime.UtcNow;

        await _uow.Countries.AddAsync(country);
        await _uow.SaveChangesAsync();

        var rate = new ShippingRate();
        rate.CountryId = country.Id;
        rate.RatePerKg = dto.RatePerKg;
        rate.CreatedAt = DateTime.UtcNow;
        rate.UpdatedAt = DateTime.UtcNow;

        await _uow.ShippingRates.AddAsync(rate);
        await _uow.SaveChangesAsync();

        country.ShippingRate = rate;
        return MapToDto(country);
    }

    public async Task<CountryDto?> UpdateAsync(int id, CountryDto dto)
    {
        var country = await _uow.Countries.GetByIdAsync(id);
        if (country == null)
            return null;

        country.Name = dto.Name.Trim();
        country.Code = dto.Code.ToUpper().Trim();
        country.IsActive = dto.IsActive;

        _uow.Countries.Update(country);

        var rate = await _uow.ShippingRates.GetByCountryIdAsync(id);
        if (rate != null)
        {
            rate.RatePerKg = dto.RatePerKg;
            _uow.ShippingRates.Update(rate);
        }

        await _uow.SaveChangesAsync();
        return MapToDto(country);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var country = await _uow.Countries.GetByIdAsync(id);
        if (country == null)
            return false;

        _uow.Countries.Delete(country);
        await _uow.SaveChangesAsync();
        return true;
    }

    private CountryDto MapToDto(Country c)
    {
        var dto = new CountryDto();
        dto.Id = c.Id;
        dto.Name = c.Name;
        dto.Code = c.Code;
        dto.IsActive = c.IsActive;

        if (c.ShippingRate != null)
            dto.RatePerKg = c.ShippingRate.RatePerKg;
        else
            dto.RatePerKg = 0;

        return dto;
    }
}
