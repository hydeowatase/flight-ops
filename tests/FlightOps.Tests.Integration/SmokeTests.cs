using System.Net.Http.Json;
using FlightOps.Application.DTOs;
using FluentAssertions;

namespace FlightOps.Tests.Integration;

[Collection("Integration")]
public sealed class SmokeTests
{
    private readonly ApiFactory _factory;

    public SmokeTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Airports_endpoint_returns_seeded_data()
    {
        var client = _factory.CreateClient();

        var airports = await client.GetFromJsonAsync<AirportResponse[]>("/api/v1/airports");

        airports.Should().NotBeNull();
        airports!.Should().HaveCount(10);
    }
}
