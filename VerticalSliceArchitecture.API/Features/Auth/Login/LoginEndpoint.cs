using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using VerticalSliceArchitecture.API.Configuration;
using VerticalSliceArchitecture.API.Configuration.Auth;

namespace VerticalSliceArchitecture.API.Features.Auth.Login;

internal class LoginEndpoint(IOptions<AuthenticationSettings> settings) : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/auth/login/{provider}", (string provider) =>
        {
            if (!settings.Value.OpenIdConnect
                .Any(x => x.Enabled && x.Name.Equals(provider, StringComparison.OrdinalIgnoreCase)))
            {
                return TypedResults.NotFound();
            }

            var properties = new AuthenticationProperties()
            {
                IsPersistent = true,
                RedirectUri = Constants.LoginRedirectUrl,
            };

            return Results.Challenge(properties, [provider]);
        })
            .AllowAnonymous();
    }
}