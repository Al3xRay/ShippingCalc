using ShippingCalc.Domain.Enums;

namespace ShippingCalc.Domain.DTOs;

public class ShippingRequestDto
{
    public decimal Weight { get; set; }
    public WeightUnit Unit { get; set; }
    public string CountryCode { get; set; } = "";
}
