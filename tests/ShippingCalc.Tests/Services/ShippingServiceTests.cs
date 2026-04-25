using Moq;
using ShippingCalc.Application.Services;
using ShippingCalc.Domain.DTOs;
using ShippingCalc.Domain.Entities;
using ShippingCalc.Domain.Enums;
using ShippingCalc.Domain.Interfaces;

namespace ShippingCalc.Tests.Services;

public class ShippingServiceTests
{
    private Mock<IShippingRateRepository> _mockRateRepo;
    private ShippingService _service;

    private ShippingRate CrearTarifa(string code, string name, decimal rate)
    {
        var tarifa = new ShippingRate();
        tarifa.Id = 1;
        tarifa.CountryId = 1;
        tarifa.RatePerKg = rate;
        tarifa.Country = new Country();
        tarifa.Country.Id = 1;
        tarifa.Country.Name = name;
        tarifa.Country.Code = code;
        tarifa.Country.IsActive = true;
        return tarifa;
    }

    public ShippingServiceTests()
    {
        _mockRateRepo = new Mock<IShippingRateRepository>();
        _service = new ShippingService(_mockRateRepo.Object);
    }

    [Fact]
    public async Task Calculate_India_10Kg_Returns_50()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("IN"))
            .ReturnsAsync(CrearTarifa("IN", "India", 5.00m));

        var request = new ShippingRequestDto();
        request.Weight = 10;
        request.Unit = WeightUnit.Kg;
        request.CountryCode = "IN";

        var result = await _service.CalculateAsync(request);

        Assert.Equal(50.00m, result.TotalCost);
        Assert.Equal("kg", result.OriginalUnit);
        Assert.Equal("India", result.CountryName);
    }

    [Fact]
    public async Task Calculate_US_10Kg_Returns_80()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("US"))
            .ReturnsAsync(CrearTarifa("US", "Estados Unidos", 8.00m));

        var request = new ShippingRequestDto();
        request.Weight = 10;
        request.Unit = WeightUnit.Kg;
        request.CountryCode = "US";

        var result = await _service.CalculateAsync(request);

        Assert.Equal(80.00m, result.TotalCost);
    }

    [Fact]
    public async Task Calculate_UK_10Kg_Returns_100()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("UK"))
            .ReturnsAsync(CrearTarifa("UK", "Reino Unido", 10.00m));

        var request = new ShippingRequestDto();
        request.Weight = 10;
        request.Unit = WeightUnit.Kg;
        request.CountryCode = "UK";

        var result = await _service.CalculateAsync(request);

        Assert.Equal(100.00m, result.TotalCost);
    }

    [Fact]
    public async Task Calculate_India_22Lb_Returns_ApproxTo_4990()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("IN"))
            .ReturnsAsync(CrearTarifa("IN", "India", 5.00m));

        var request = new ShippingRequestDto();
        request.Weight = 22;
        request.Unit = WeightUnit.Lb;
        request.CountryCode = "IN";

        var result = await _service.CalculateAsync(request);

        Assert.True(result.TotalCost >= 49.88m && result.TotalCost <= 49.91m,
            "Esperado ~49.90, recibido " + result.TotalCost);
        Assert.Equal("lb", result.OriginalUnit);
    }

    [Fact]
    public async Task Calculate_UK_10Lb_Returns_ApproxTo_4536()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("UK"))
            .ReturnsAsync(CrearTarifa("UK", "Reino Unido", 10.00m));

        var request = new ShippingRequestDto();
        request.Weight = 10;
        request.Unit = WeightUnit.Lb;
        request.CountryCode = "UK";

        var result = await _service.CalculateAsync(request);

        Assert.Equal(45.36m, result.TotalCost);
    }

    [Fact]
    public async Task Calculate_ZeroWeight_ThrowsArgumentException()
    {
        var request = new ShippingRequestDto();
        request.Weight = 0;
        request.Unit = WeightUnit.Kg;
        request.CountryCode = "IN";

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CalculateAsync(request));
    }

    [Fact]
    public async Task Calculate_NegativeWeight_ThrowsArgumentException()
    {
        var request = new ShippingRequestDto();
        request.Weight = -5;
        request.Unit = WeightUnit.Kg;
        request.CountryCode = "US";

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CalculateAsync(request));
    }

    [Fact]
    public async Task Calculate_UnknownCountry_ThrowsKeyNotFoundException()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("JP"))
            .ReturnsAsync((ShippingRate)null);

        var request = new ShippingRequestDto();
        request.Weight = 10;
        request.Unit = WeightUnit.Kg;
        request.CountryCode = "JP";

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.CalculateAsync(request));
    }

    [Fact]
    public async Task Calculate_UK_2_5Kg_Returns_25()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("UK"))
            .ReturnsAsync(CrearTarifa("UK", "Reino Unido", 10.00m));

        var request = new ShippingRequestDto();
        request.Weight = 2.5m;
        request.Unit = WeightUnit.Kg;
        request.CountryCode = "UK";

        var result = await _service.CalculateAsync(request);

        Assert.Equal(25.00m, result.TotalCost);
    }

    [Fact]
    public async Task Calculate_US_3Lb_ResultHasTwoDecimals()
    {
        _mockRateRepo.Setup(r => r.GetByCountryCodeAsync("US"))
            .ReturnsAsync(CrearTarifa("US", "Estados Unidos", 8.00m));

        var request = new ShippingRequestDto();
        request.Weight = 3;
        request.Unit = WeightUnit.Lb;
        request.CountryCode = "US";

        var result = await _service.CalculateAsync(request);

        var decimals = BitConverter.GetBytes(decimal.GetBits(result.TotalCost)[3])[2];
        Assert.True(decimals <= 2, "TotalCost " + result.TotalCost + " tiene más de 2 decimales");
        Assert.Equal(10.89m, result.TotalCost);
    }
}
