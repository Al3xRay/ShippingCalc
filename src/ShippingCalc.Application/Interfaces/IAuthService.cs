using ShippingCalc.Domain.DTOs;

namespace ShippingCalc.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
}
