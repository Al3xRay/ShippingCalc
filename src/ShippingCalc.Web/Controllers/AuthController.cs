using Microsoft.AspNetCore.Mvc;
using ShippingCalc.Application.Interfaces;
using ShippingCalc.Domain.DTOs;

namespace ShippingCalc.Web.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var response = await _authService.LoginAsync(request);

        if (response == null)
        {
            _logger.LogWarning("Login fallido para: " + request.Username);
            return Unauthorized(new { error = "Credenciales incorrectas." });
        }

        return Ok(response);
    }
}
