using FlightOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightOps.Infrastructure.Persistence.Configurations;

public sealed class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
{
    public void Configure(EntityTypeBuilder<Aircraft> builder)
    {
        builder.ToTable("Aircrafts", t =>
        {
            t.HasCheckConstraint("CK_Aircraft_CruiseSpeed", "\"CruiseSpeedKnots\" > 0");
            t.HasCheckConstraint("CK_Aircraft_FuelBurn", "\"FuelBurnRateKgPerHour\" >= 0");
            t.HasCheckConstraint("CK_Aircraft_TakeoffFuel", "\"TakeoffFuelEffortKg\" >= 0");
        });

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Registration)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasIndex(a => a.Registration)
            .IsUnique()
            .HasDatabaseName("IX_Aircrafts_Registration");

        builder.Property(a => a.Model)
            .IsRequired()
            .HasMaxLength(60);

        builder.Property(a => a.CruiseSpeedKnots)
            .HasColumnType("double precision")
            .IsRequired();

        builder.Property(a => a.FuelBurnRateKgPerHour)
            .HasColumnType("double precision")
            .IsRequired();

        builder.Property(a => a.TakeoffFuelEffortKg)
            .HasColumnType("double precision")
            .IsRequired();
    }
}
