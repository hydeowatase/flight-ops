using FlightOps.Application.Common;
using FlightOps.Application.DTOs;

namespace FlightOps.Application.Services;

public interface IFlightService
{
    Task<FlightResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<FlightResponse>> GetPagedAsync(FlightListQuery query, CancellationToken ct = default);
    Task<FlightResponse> CreateAsync(CreateFlightRequest request, CancellationToken ct = default);
    Task<FlightResponse> UpdateAsync(Guid id, UpdateFlightRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<CalculateResponse> CalculateAsync(CalculateRequest request, CancellationToken ct = default);
}
