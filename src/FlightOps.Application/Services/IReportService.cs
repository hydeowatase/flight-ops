using FlightOps.Application.DTOs;

namespace FlightOps.Application.Services;

public interface IReportService
{
    Task<ReportSummaryResponse> GetSummaryAsync(CancellationToken ct = default);
}
