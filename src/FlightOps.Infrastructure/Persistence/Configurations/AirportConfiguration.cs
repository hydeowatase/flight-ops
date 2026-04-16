using FlightOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightOps.Infrastructure.Persistence.Configurations;

public sealed class AirportConfiguration : IEntityTypeConfiguration<Airport>
{
    public void Configure(EntityTypeBuilder<Airport> builder)
    {
        builder.ToTable("Airports");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Country)
            .IsRequired()
            .HasMaxLength(60);

        builder.Property(a => a.Latitude).IsRequired();
        builder.Property(a => a.Longitude).IsRequired();

        builder.OwnsOne(a => a.Icao, icao =>
        {
            icao.Property(x => x.Value)
                .HasColumnName("IcaoCode")
                .HasMaxLength(4)
                .IsRequired();
            icao.HasIndex(x => x.Value)
                .IsUnique()
                .HasDatabaseName("IX_Airports_IcaoCode");
        });

        builder.OwnsOne(a => a.Iata, iata =>
        {
            iata.Property(x => x.Value)
                .HasColumnName("IataCode")
                .HasMaxLength(3)
                .IsRequired();
            iata.HasIndex(x => x.Value)
                .IsUnique()
                .HasDatabaseName("IX_Airports_IataCode");
        });
    }
}
