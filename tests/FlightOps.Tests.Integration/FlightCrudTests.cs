using System.Net;
using System.Net.Http.Json;
using FlightOps.Application.DTOs;
using FluentAssertions;

namespace FlightOps.Tests.Integration;

[Collection("Integration")]
public sealed class FlightCrudTests
{
    private readonly HttpClient _client;

    public FlightCrudTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<(AirportResponse[] airports, AircraftResponse[] aircraft)> GetSeedDataAsync()
    {
        var airports = await _client.GetFromJsonAsync<AirportResponse[]>("/api/v1/airports");
        var aircraft = await _client.GetFromJsonAsync<AircraftResponse[]>("/api/v1/aircraft");
        return (airports!, aircraft!);
    }

    [Fact]
    public async Task Create_flight_returns_201_with_calculated_fields()
    {
        var (airports, aircraft) = await GetSeedDataAsync();
        var egll = airports.First(a => a.Icao == "EGLL");
        var omdb = airports.First(a => a.Icao == "OMDB");
        var a320 = aircraft.First(a => a.Registration == "G-EZBA");

        var request = new CreateFlightRequest(egll.Id, omdb.Id, a320.Id, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));

        var response = await _client.PostAsJsonAsync("/api/v1/flights", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var flight = await response.Content.ReadFromJsonAsync<FlightResponse>();
        flight.Should().NotBeNull();
        flight!.DistanceKm.Should().BeApproximately(5500, 300); // EGLL-OMDB ~5500 km +-5%
        flight.FlightTimeHours.Should().BeGreaterThan(0);
        flight.TotalFuelKg.Should().BeGreaterThan(0);

        // Round-trip check
        var fetched = await _client.GetFromJsonAsync<FlightResponse>($"/api/v1/flights/{flight.Id}");
        fetched.Should().NotBeNull();
        fetched!.DistanceKm.Should().Be(flight.DistanceKm);
    }

    [Fact]
    public async Task Update_flight_recalculates_on_aircraft_change()
    {
        var (airports, aircraft) = await GetSeedDataAsync();
        var egll = airports.First(a => a.Icao == "EGLL");
        var lfpg = airports.First(a => a.Icao == "LFPG");
        var a320 = aircraft.First(a => a.Registration == "G-EZBA");
        var b777 = aircraft.First(a => a.Registration == "G-STBA");

        var createReq = new CreateFlightRequest(egll.Id, lfpg.Id, a320.Id, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)));
        var createResp = await _client.PostAsJsonAsync("/api/v1/flights", createReq);
        var created = await createResp.Content.ReadFromJsonAsync<FlightResponse>();

        var updateReq = new UpdateFlightRequest(egll.Id, lfpg.Id, b777.Id, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)));
        var updateResp = await _client.PutAsJsonAsync($"/api/v1/flights/{created!.Id}", updateReq);
        updateResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await updateResp.Content.ReadFromJsonAsync<FlightResponse>();
        updated.Should().NotBeNull();
        // B777 has different cruise speed and fuel burn rate
        updated!.TotalFuelKg.Should().NotBe(created.TotalFuelKg);
        updated.FlightTimeHours.Should().NotBe(created.FlightTimeHours);
    }

    [Fact]
    public async Task Report_aggregates_match_created_flights()
    {
        var (airports, aircraft) = await GetSeedDataAsync();
        var kjfk = airports.First(a => a.Icao == "KJFK");
        var klax = airports.First(a => a.Icao == "KLAX");
        var lppt = airports.First(a => a.Icao == "LPPT");
        var a320 = aircraft.First(a => a.Registration == "G-EZBA");

        var req1 = new CreateFlightRequest(kjfk.Id, klax.Id, a320.Id, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)));
        var req2 = new CreateFlightRequest(kjfk.Id, lppt.Id, a320.Id, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4)));

        var resp1 = await (await _client.PostAsJsonAsync("/api/v1/flights", req1)).Content.ReadFromJsonAsync<FlightResponse>();
        var resp2 = await (await _client.PostAsJsonAsync("/api/v1/flights", req2)).Content.ReadFromJsonAsync<FlightResponse>();

        var report = await _client.GetFromJsonAsync<ReportSummaryResponse>("/api/v1/reports/flights");
        report.Should().NotBeNull();
        report!.TotalFlights.Should().BeGreaterThanOrEqualTo(2);

        // Aggregates should include at least our two flights
        report.TotalDistanceKm.Should().BeGreaterThanOrEqualTo(resp1!.DistanceKm + resp2!.DistanceKm - 1);
        report.TotalFuelKg.Should().BeGreaterThanOrEqualTo(resp1.TotalFuelKg + resp2.TotalFuelKg - 1);
    }

    [Fact]
    public async Task Create_flight_same_airport_returns_400()
    {
        var (airports, aircraft) = await GetSeedDataAsync();
        var egll = airports.First(a => a.Icao == "EGLL");
        var a320 = aircraft.First(a => a.Registration == "G-EZBA");

        var request = new CreateFlightRequest(egll.Id, egll.Id, a320.Id, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        var response = await _client.PostAsJsonAsync("/api/v1/flights", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("Departure and destination airports must differ");
    }
}
