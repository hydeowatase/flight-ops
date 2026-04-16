using FlightOps.Application.DTOs;
using FluentValidation;

namespace FlightOps.Application.Validators;

public sealed class CalculateRequestValidator : AbstractValidator<CalculateRequest>
{
    public CalculateRequestValidator()
    {
        RuleFor(x => x.DepartureAirportId).NotEmpty();
        RuleFor(x => x.DestinationAirportId).NotEmpty();
        RuleFor(x => x.AircraftId).NotEmpty();

        RuleFor(x => x.DestinationAirportId)
            .NotEqual(x => x.DepartureAirportId)
            .WithMessage("Departure and destination airports must differ.");
    }
}
