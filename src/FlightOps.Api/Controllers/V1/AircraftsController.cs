using FlightOps.Application.DTOs;
using FlightOps.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlightOps.Api.Controllers.V1;

[ApiController]
[Route("api/v1/aircraft")]
public sealed class AircraftsController : ControllerBase
{
    private readonly IAircraftService _aircraft;

    public AircraftsController(IAircraftService aircraft)
    {
        _aircraft = aircraft;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AircraftResponse>>> GetAll(CancellationToken ct) =>
        Ok(await _aircraft.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AircraftResponse>> GetById(Guid id, CancellationToken ct)
    {
        var aircraft = await _aircraft.GetByIdAsync(id, ct);
        return aircraft is null ? NotFound() : Ok(aircraft);
    }
}
