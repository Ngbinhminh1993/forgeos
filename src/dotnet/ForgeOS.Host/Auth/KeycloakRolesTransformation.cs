using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace ForgeOS.Host.Auth;

// Keycloak puts roles inside "realm_access": { "roles": [...] }.
// .NET wants one "role" claim per role. This copies them across.
// Runs on every request, AFTER the card (token) has been checked.
internal sealed class KeycloakRolesTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity { IsAuthenticated: true } identity
            || identity.HasClaim(c => c.Type == "role"))          // already done (it can run twice)
            return Task.FromResult(principal);

        // The whole box arrives as one JSON text: {"roles":["tenant-admin", ...]}
        var realmAccess = identity.FindFirst("realm_access")?.Value;
        if (realmAccess is null)
            return Task.FromResult(principal);

        using var json = JsonDocument.Parse(realmAccess);
        if (json.RootElement.TryGetProperty("roles", out var roles))
        {
            foreach (var role in roles.EnumerateArray())
            {
                if (role.GetString() is { } name)
                    identity.AddClaim(new Claim("role", name));   // one line per job title
            }
        }

        return Task.FromResult(principal);
    }
}
