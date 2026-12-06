using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using VerticalSliceArchitecture.API.Configuration.Auth;
using VerticalSliceArchitecture.API.Configuration.Auth.Events;

namespace VerticalSliceArchitecture.API.Configuration.Auth;

internal static class AuthConfiguration
{
    internal static void AddAuthentication(this IServiceCollection services, IConfigurationManager configuration)
    {
        var settings = configuration
            .GetRequiredSection(nameof(AppSettings.Authentication))
            .Get<AuthenticationSettings>();

        if (settings != null)
        {
            var auth = services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            });

            auth.AddCookieAuth();
            auth.AddJwtProviders(settings);
            auth.AddOidcProviders(settings);

            services.AddAuthorization(options =>
            {
                options.DefaultPolicy = CreatePolicy(settings);
            });
        }
    }

    private static void AddCookieAuth(this AuthenticationBuilder auth)
    {
        auth.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
        {
            options.Cookie.Name = "__Host-auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.ExpireTimeSpan = TimeSpan.FromHours(1);
            options.SlidingExpiration = true;

            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };

            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });
    }

    private static void AddOidcProviders(this AuthenticationBuilder auth, AuthenticationSettings settings)
    {
        var providers = settings.OpenIdConnect.Where(x => x.Enabled);

        foreach (OpenIdConnectSettings provider in providers)
        {
            string scheme = provider.Name.ToLowerInvariant();

            auth.AddOpenIdConnect(scheme, options =>
            {
                options.Authority = provider.Authority;
                options.ClientId = provider.ClientId;
                options.ClientSecret = provider.ClientSecret;
                options.CallbackPath = provider.CallbackPath ?? $"/signin-oidc/{scheme}";

                options.Scope.Add("openid");
                options.Scope.Add("email");
                options.Scope.Add("profile");

                options.ResponseType = OpenIdConnectResponseType.Code;
                options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.UsePkce = true;
                options.GetClaimsFromUserInfoEndpoint = true;
                options.RequireHttpsMetadata = true;
                options.MapInboundClaims = true;

                options.EventsType = typeof(OidcEvents);
            });
        }
    }

    private static void AddJwtProviders(this AuthenticationBuilder auth, AuthenticationSettings settings)
    {
        var providers = settings.JwtBearer.Where(x => x.Enabled);

        foreach (JwtBearerSettings provider in providers)
        {
            auth.AddJwtBearer(provider.Name.ToLowerInvariant(), options =>
            {
                options.Authority = provider.Authority;
                options.Audience = provider.Audience;
                options.SaveToken = true;
                options.RequireHttpsMetadata = true;
                options.MapInboundClaims = true;

                options.EventsType = typeof(JwtEvents);
            });
        }
    }

    private static AuthorizationPolicy CreatePolicy(AuthenticationSettings settings)
    {
        var schemes = new List<string>();

        if (settings.LocalLoginEnabled || 
            settings.OpenIdConnect.Any(x => x.Enabled))
        {
            schemes.Add(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        schemes.AddRange(settings.JwtBearer
            .Where(x => x.Enabled)
            .Select(x => x.Name.ToLowerInvariant()));

        if (schemes.Count == 0)
            throw new InvalidOperationException("No authentication schemes found.");

        var builder = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddAuthenticationSchemes(schemes.ToArray());

        return builder.Build();
    }
}
