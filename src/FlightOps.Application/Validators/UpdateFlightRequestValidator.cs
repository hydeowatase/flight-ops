using FlightOps.Application.DTOs;
using FluentValidation;

namespace FlightOps.Application.Validators;

public sealed class UpdateFlightRequestValidator : AbstractValidator<UpdateFlightRequest>
{
    public UpdateFlightRequestValidator()
    {
        RuleFor(x => x.DepartureAirportId).NotEmpty();
        RuleFor(x => x.DestinationAirportId).NotEmpty();
        RuleFor(x => x.AircraftId).NotEmpty();

        RuleFor(x => x.DestinationAirportId)
            .NotEqual(x => x.DepartureAirportId)
            .WithMessage("Departure and destination airports must differ.");

        RuleFor(x => x.ScheduledDate)
            .Must(d => d >= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Scheduled date must be today or later.");
    }
}
