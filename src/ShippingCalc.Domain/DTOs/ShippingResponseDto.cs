namespace ShippingCalc.Domain.DTOs;

public class ShippingResponseDto
{
    public decimal OriginalWeight { get; set; }
    public string OriginalUnit { get; set; } = "";
    public decimal WeightInKg { get; set; }
    public string CountryName { get; set; } = "";
    public decimal RatePerKg { get; set; }
    public decimal TotalCost { get; set; }
    public string Currency { get; set; } = "USD";
}
