using Microsoft.Extensions.Options;
using VerticalSliceArchitecture.API.Middleware;

namespace VerticalSliceArchitecture.API.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this WebApplication app)
    {
        return app.UseMiddleware<HeadersMiddleware>();
    }

    public static IApplicationBuilder UseCsrfProtection(this WebApplication app)
    {
        return app.UseMiddleware<CsrfMiddleware>();
    }

    public static IApplicationBuilder UseMaintenanceMode(this WebApplication app)
    {
        return app.UseMiddleware<MaintenanceMiddleware>();
    }

    public static IApplicationBuilder UseCompression(this WebApplication app)
    {
        var settings = app.Services.GetRequiredService<IOptions<AppSettings>>();
        if (settings.Value.CompressResponses)
        {
            app.UseResponseCompression();
        }

        return app;
    }
}
