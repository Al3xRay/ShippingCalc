namespace ShippingCalc.Domain.DTOs;

public class CountryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public decimal RatePerKg { get; set; }
    public bool IsActive { get; set; } = true;
}
