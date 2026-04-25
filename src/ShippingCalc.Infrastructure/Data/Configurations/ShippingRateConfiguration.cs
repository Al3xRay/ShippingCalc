using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShippingCalc.Domain.Entities;

namespace ShippingCalc.Infrastructure.Data.Configurations;

public class ShippingRateConfiguration : IEntityTypeConfiguration<ShippingRate>
{
    public void Configure(EntityTypeBuilder<ShippingRate> builder)
    {
        builder.ToTable("ShippingRates");
        builder.HasKey(sr => sr.Id);

        builder.Property(sr => sr.RatePerKg)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(sr => sr.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(sr => sr.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(sr => sr.Country)
            .WithOne(c => c.ShippingRate)
            .HasForeignKey<ShippingRate>(sr => sr.CountryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
