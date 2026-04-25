namespace ShippingCalc.Domain.Entities;

public class ShippingRate
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public decimal RatePerKg { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Country Country { get; set; }
}
