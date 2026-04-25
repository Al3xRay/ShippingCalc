using ShippingCalc.Domain.DTOs;

namespace ShippingCalc.Application.Interfaces;

public interface IShippingService
{
    Task<ShippingResponseDto> CalculateAsync(ShippingRequestDto request);
}
