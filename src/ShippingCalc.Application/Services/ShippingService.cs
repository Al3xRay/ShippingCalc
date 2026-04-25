using ShippingCalc.Application.Interfaces;
using ShippingCalc.Domain.DTOs;
using ShippingCalc.Domain.Enums;
using ShippingCalc.Domain.Interfaces;

namespace ShippingCalc.Application.Services;

public class ShippingService : IShippingService
{
    private readonly IShippingRateRepository _rateRepository;

    public ShippingService(IShippingRateRepository rateRepository)
    {
        _rateRepository = rateRepository;
    }

    public async Task<ShippingResponseDto> CalculateAsync(ShippingRequestDto request)
    {
        if (request.Weight <= 0)
            throw new ArgumentException("El peso debe ser un número mayor a 0.");

        if (request.CountryCode == null || request.CountryCode.Trim() == "")
            throw new ArgumentException("Debe seleccionar un país de destino.");

        var rate = await _rateRepository.GetByCountryCodeAsync(request.CountryCode);
        if (rate == null)
            throw new KeyNotFoundException("No se encontró una tarifa activa para el país '" + request.CountryCode + "'.");

        decimal weightInKg;
        if (request.Unit == WeightUnit.Lb)
        {
            weightInKg = Math.Round(request.Weight * 0.453592m, 5);
        }
        else
        {
            weightInKg = request.Weight;
        }

        decimal totalCost = Math.Round(weightInKg * rate.RatePerKg, 2);

        var result = new ShippingResponseDto();
        result.OriginalWeight = request.Weight;
        result.OriginalUnit = request.Unit == WeightUnit.Lb ? "lb" : "kg";
        result.WeightInKg = Math.Round(weightInKg, 2);
        result.CountryName = rate.Country.Name;
        result.RatePerKg = rate.RatePerKg;
        result.TotalCost = totalCost;
        result.Currency = "USD";

        return result;
    }
}
