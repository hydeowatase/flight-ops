using FlightOps.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace FlightOps.Infrastructure.Stubs;

public sealed class NoOpFlightApprovalWorkflow : IFlightApprovalWorkflow
{
    private readonly ILogger<NoOpFlightApprovalWorkflow> _logger;

    public NoOpFlightApprovalWorkflow(ILogger<NoOpFlightApprovalWorkflow> logger)
    {
        _logger = logger;
    }

    public Task StartAsync(Guid flightId, CancellationToken ct = default)
    {
        _logger.LogInformation("NoOp workflow: StartAsync called for flight {FlightId}", flightId);
        return Task.CompletedTask;
    }
}
