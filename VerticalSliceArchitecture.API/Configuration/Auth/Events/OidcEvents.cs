using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using System.Security.Authentication;
using System.Security.Claims;
using VerticalSliceArchitecture.API.Configuration.Auth.Claims;
using VerticalSliceArchitecture.Domain.Entities;
using VerticalSliceArchitecture.Domain.Enums;
using VerticalSliceArchitecture.Infrastructure.Database.Providers.Contracts;

namespace VerticalSliceArchitecture.API.Configuration.Auth.Providers;

public class OidcEvents(ILoginProvider loginProvider, IClaimsFactory factory) : OpenIdConnectEvents
{
    public override async Task TicketReceived(TicketReceivedContext context)
    {
        if (context.Principal?.Identity is not ClaimsIdentity identity)
        {
            throw new AuthenticationException("Missing claims identity");
        }

        var email = identity.FindFirst(ClaimTypes.Email)?.Value;
        var identifier = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(identifier))
            throw new AuthenticationException("Missing name identifier");
        if (string.IsNullOrWhiteSpace(email))
            throw new AuthenticationException("Missing email address claim");

        identity.AddClaim(new Claim(ClaimTypes.AuthenticationMethod, context.Scheme.Name));

        User? user = await loginProvider.GetUser(identifier, new EmailAddress(email), context.HttpContext.RequestAborted);

        if (user?.Status == EntityStatus.Active)
        {
            identity.AddClaims(factory.CreateClaims(user));
        }
    }
}