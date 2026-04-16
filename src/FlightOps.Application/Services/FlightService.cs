using FlightOps.Application.Common;
using FlightOps.Application.DTOs;
using FlightOps.Application.Mappers;
using FlightOps.Application.Validators;
using FlightOps.Domain.Interfaces;
using FlightOps.Domain.Services;
using FluentValidation;

namespace FlightOps.Application.Services;

public sealed class FlightService : IFlightService
{
    private readonly IFlightRepository _flights;
    private readonly IAirportRepository _airports;
    private readonly IAircraftRepository _aircraft;

    public FlightService(
        IFlightRepository flights,
        IAirportRepository airports,
        IAircraftRepository aircraft)
    {
        _flights = flights;
        _airports = airports;
        _aircraft = aircraft;
    }

    public async Task<FlightResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var flight = await _flights.GetByIdAsync(id, ct);
        return flight is null ? null : FlightMapper.ToResponse(flight);
    }

    public async Task<PagedResult<FlightResponse>> GetPagedAsync(FlightListQuery query, CancellationToken ct = default)
    {
        var ascending = !string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
        var (items, total) = await _flights.GetPagedAsync(query.Page, query.PageSize, query.SortBy, ascending, ct);
        var mapped = items.Select(FlightMapper.ToResponse).ToList();
        return new PagedResult<FlightResponse>(mapped, query.Page, query.PageSize, total);
    }

    public async Task<FlightResponse> CreateAsync(CreateFlightRequest request, CancellationToken ct = default)
    {
        await new CreateFlightRequestValidator().ValidateAndThrowAsync(request, ct);

        var departure = await _airports.GetByIdAsync(request.DepartureAirportId, ct)
            ?? throw new KeyNotFoundException($"Departure airport {request.DepartureAirportId} not found.");
        var destination = await _airports.GetByIdAsync(request.DestinationAirportId, ct)
            ?? throw new KeyNotFoundException($"Destination airport {request.DestinationAirportId} not found.");
        var aircraft = await _aircraft.GetByIdAsync(request.AircraftId, ct)
            ?? throw new KeyNotFoundException($"Aircraft {request.AircraftId} not found.");

        var (distanceKm, flightTimeHours, totalFuelKg) =
            FlightCalculationService.ComputeFlightMetrics(departure, destination, aircraft);

        var flight = FlightMapper.ToDomain(request, distanceKm, flightTimeHours, totalFuelKg);
        await _flights.AddAsync(flight, ct);

        return FlightMapper.ToResponse(flight);
    }

    public async Task<FlightResponse> UpdateAsync(Guid id, UpdateFlightRequest request, CancellationToken ct = default)
    {
        await new UpdateFlightRequestValidator().ValidateAndThrowAsync(request, ct);

        var flight = await _flights.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Flight {id} not found.");

        var departure = await _airports.GetByIdAsync(request.DepartureAirportId, ct)
            ?? throw new KeyNotFoundException($"Departure airport {request.DepartureAirportId} not found.");
        var destination = await _airports.GetByIdAsync(request.DestinationAirportId, ct)
            ?? throw new KeyNotFoundException($"Destination airport {request.DestinationAirportId} not found.");
        var aircraft = await _aircraft.GetByIdAsync(request.AircraftId, ct)
            ?? throw new KeyNotFoundException($"Aircraft {request.AircraftId} not found.");

        var (distanceKm, flightTimeHours, totalFuelKg) =
            FlightCalculationService.ComputeFlightMetrics(departure, destination, aircraft);

        flight.UpdateItinerary(
            request.DepartureAirportId,
            request.DestinationAirportId,
            request.AircraftId,
            request.ScheduledDate,
            distanceKm,
            flightTimeHours,
            totalFuelKg);

        await _flights.UpdateAsync(flight, ct);
        return FlightMapper.ToResponse(flight);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var flight = await _flights.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Flight {id} not found.");
        await _flights.DeleteAsync(flight, ct);
    }

    public async Task<CalculateResponse> CalculateAsync(CalculateRequest request, CancellationToken ct = default)
    {
        await new CalculateRequestValidator().ValidateAndThrowAsync(request, ct);

        var departure = await _airports.GetByIdAsync(request.DepartureAirportId, ct)
            ?? throw new KeyNotFoundException($"Departure airport {request.DepartureAirportId} not found.");
        var destination = await _airports.GetByIdAsync(request.DestinationAirportId, ct)
            ?? throw new KeyNotFoundException($"Destination airport {request.DestinationAirportId} not found.");
        var aircraft = await _aircraft.GetByIdAsync(request.AircraftId, ct)
            ?? throw new KeyNotFoundException($"Aircraft {request.AircraftId} not found.");

        var (distanceKm, flightTimeHours, totalFuelKg) =
            FlightCalculationService.ComputeFlightMetrics(departure, destination, aircraft);

        return new CalculateResponse(distanceKm, flightTimeHours, totalFuelKg);
    }
}
