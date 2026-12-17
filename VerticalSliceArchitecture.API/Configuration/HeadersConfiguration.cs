using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

namespace VerticalSliceArchitecture.API.Configuration;

internal static class HeadersConfiguration
{
    /// <summary>
    /// Preserves client information when running behind a reverse proxy.
    /// </summary>
    internal static IServiceCollection AddForwardedHeaders(this IServiceCollection services, IConfiguration config)
    {
        return services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = 
                ForwardedHeaders.XForwardedFor | 
                ForwardedHeaders.XForwardedProto;

            foreach (var proxy in config.GetSection("ForwardedHeaders:KnownProxies").GetChildren())
            {
                if (IPAddress.TryParse(proxy?.Value, out var value))
                {
                    options.KnownProxies.Add(value);
                }
            }

            foreach (var network in config.GetSection("ForwardedHeaders:KnownNetworks").GetChildren())
            {
                if (System.Net.IPNetwork.TryParse(network?.Value, out var value))
                {
                    options.KnownIPNetworks.Add(value);
                }
            }
        });
    }
}
