using Microsoft.AspNetCore.Mvc;
using ShippingCalc.Application.Interfaces;
using ShippingCalc.Domain.DTOs;

namespace ShippingCalc.Web.Controllers;

[ApiController]
[Route("api/shipping")]
public class ShippingController : ControllerBase
{
    private readonly IShippingService _shippingService;
    private readonly ILogger<ShippingController> _logger;

    public ShippingController(IShippingService shippingService, ILogger<ShippingController> logger)
    {
        _shippingService = shippingService;
        _logger = logger;
    }

    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] ShippingRequestDto request)
    {
        try
        {
            var result = await _shippingService.CalculateAsync(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Validación fallida: " + ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("País no encontrado: " + ex.Message);
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en Calculate");
            return StatusCode(500, new { error = "Error interno del servidor." });
        }
    }
}
