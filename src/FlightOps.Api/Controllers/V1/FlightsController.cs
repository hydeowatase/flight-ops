using FlightOps.Application.Common;
using FlightOps.Application.DTOs;
using FlightOps.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightOps.Api.Controllers.V1;

[ApiController]
[Route("api/v1/flights")]
[Authorize(Roles = "FlightOps,Viewer")]
public sealed class FlightsController : ControllerBase
{
    private readonly IFlightService _flights;

    public FlightsController(IFlightService flights)
    {
        _flights = flights;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<FlightResponse>>> GetAll(
        [FromQuery] FlightListQuery query, CancellationToken ct) =>
        Ok(await _flights.GetPagedAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FlightResponse>> GetById(Guid id, CancellationToken ct)
    {
        var flight = await _flights.GetByIdAsync(id, ct);
        return flight is null ? NotFound() : Ok(flight);
    }

    [HttpPost]
    [Authorize(Roles = "FlightOps")]
    public async Task<ActionResult<FlightResponse>> Create(
        [FromBody] CreateFlightRequest request, CancellationToken ct)
    {
        var result = await _flights.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "FlightOps")]
    public async Task<ActionResult<FlightResponse>> Update(
        Guid id, [FromBody] UpdateFlightRequest request, CancellationToken ct) =>
        Ok(await _flights.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "FlightOps")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _flights.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<CalculateResponse>> Calculate(
        [FromBody] CalculateRequest request, CancellationToken ct) =>
        Ok(await _flights.CalculateAsync(request, ct));
}
