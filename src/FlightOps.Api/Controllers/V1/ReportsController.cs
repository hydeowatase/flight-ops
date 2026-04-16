using FlightOps.Application.DTOs;
using FlightOps.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightOps.Api.Controllers.V1;

[ApiController]
[Route("api/v1/reports")]
[Authorize(Roles = "FlightOps,Viewer")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports)
    {
        _reports = reports;
    }

    [HttpGet("flights")]
    [ResponseCache(Duration = 30)]
    public async Task<ActionResult<ReportSummaryResponse>> GetFlightSummary(CancellationToken ct) =>
        Ok(await _reports.GetSummaryAsync(ct));
}
