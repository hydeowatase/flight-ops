using FlightOps.Application.Interfaces;

namespace FlightOps.Api.Auth;

public sealed class DevAuthenticationContext : IAuthenticationContext
{
    public string UserId => "dev-user";
    public bool IsInRole(string role) => true;
}
