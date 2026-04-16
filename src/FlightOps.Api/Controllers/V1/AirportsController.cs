using FlightOps.Application.DTOs;
using FlightOps.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlightOps.Api.Controllers.V1;

[ApiController]
[Route("api/v1/airports")]
public sealed class AirportsController : ControllerBase
{
    private readonly IAirportService _airports;

    public AirportsController(IAirportService airports)
    {
        _airports = airports;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AirportResponse>>> GetAll(CancellationToken ct) =>
        Ok(await _airports.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AirportResponse>> GetById(Guid id, CancellationToken ct)
    {
        var airport = await _airports.GetByIdAsync(id, ct);
        return airport is null ? NotFound() : Ok(airport);
    }
}
