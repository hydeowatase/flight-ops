namespace FlightOps.Application.Interfaces;

/// <summary>
/// Seam for Camunda 8 / Zeebe workflow orchestration.
/// A real adapter would inject IZeebeClient and call
///   client.NewCreateProcessInstanceCommand()
///         .BpmnProcessId("flight-approval").LatestVersion().Send()
/// BPMN diagram location: /workflows/flight-approval.bpmn (placeholder in Phase 1).
/// Registration swap: services.AddScoped&lt;IFlightApprovalWorkflow, ZeebeFlightApprovalWorkflow&gt;()
/// </summary>
public interface IFlightApprovalWorkflow
{
    Task StartAsync(Guid flightId, CancellationToken ct = default);
}