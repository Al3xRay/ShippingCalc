using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShippingCalc.Application.Interfaces;
using ShippingCalc.Domain.DTOs;

namespace ShippingCalc.Web.Controllers;

[ApiController]
public class CountryController : ControllerBase
{
    private readonly ICountryService _countryService;
    private readonly ILogger<CountryController> _logger;

    public CountryController(ICountryService countryService, ILogger<CountryController> logger)
    {
        _countryService = countryService;
        _logger = logger;
    }

    [HttpGet("api/countries")]
    public async Task<IActionResult> GetAll()
    {
        var countries = await _countryService.GetAllAsync();
        return Ok(countries);
    }

    [HttpPost("api/admin/countries")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create([FromBody] CountryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var created = await _countryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear país");
            return StatusCode(500, new { error = "Error al crear el país." });
        }
    }

    [HttpPut("api/admin/countries/{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Update(int id, [FromBody] CountryDto dto)
    {
        var updated = await _countryService.UpdateAsync(id, dto);
        if (updated == null)
            return NotFound(new { error = "País " + id + " no encontrado." });

        return Ok(updated);
    }

    [HttpDelete("api/admin/countries/{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _countryService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { error = "País " + id + " no encontrado." });

        return NoContent();
    }
}
