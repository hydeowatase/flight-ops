using FlightOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightOps.Infrastructure.Persistence.Configurations;

public sealed class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.ToTable("Flights");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.ScheduledDate).IsRequired();

        builder.Property(f => f.DistanceKm)
            .HasColumnType("double precision")
            .IsRequired();

        builder.Property(f => f.FlightTimeHours)
            .HasColumnType("double precision")
            .IsRequired();

        builder.Property(f => f.TotalFuelKg)
            .HasColumnType("double precision")
            .IsRequired();

        builder.HasOne<Airport>()
            .WithMany()
            .HasForeignKey(f => f.DepartureAirportId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Airport>()
            .WithMany()
            .HasForeignKey(f => f.DestinationAirportId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Aircraft>()
            .WithMany()
            .HasForeignKey(f => f.AircraftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(f => f.DepartureAirportId);
        builder.HasIndex(f => f.DestinationAirportId);
        builder.HasIndex(f => f.AircraftId);
    }
}
