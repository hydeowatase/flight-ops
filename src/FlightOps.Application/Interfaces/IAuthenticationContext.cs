namespace FlightOps.Application.Interfaces;

/// <summary>
/// Provides the identity of the currently authenticated user.
/// In dev: implemented by DevAuthHandler returning a fixed "dev-user" principal.
/// In production: resolved from the JWT claims principal injected by Keycloak/Entra ID middleware.
/// Swap point: Program.cs — replace AddAuthentication("Dev") with AddJwtBearer(...).
/// Role claims "FlightOps" / "Viewer" map to Keycloak group names or Entra App Role values.
/// </summary>
public interface IAuthenticationContext
{
    string UserId { get; }
    bool IsInRole(string role);
}