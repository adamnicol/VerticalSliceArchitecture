using System.Diagnostics;

namespace VerticalSliceArchitecture.API.Configuration;

internal static class ErrorConfiguration
{
    internal static IServiceCollection AddErrorConfiguration(this IServiceCollection services)
    {
        return services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                // Adds the endpoint URL to the error response.
                ctx.ProblemDetails.Instance = ctx.HttpContext.Request.Path;

                // Allows correlation between error responses and error log entries.
                ctx.ProblemDetails.Extensions["traceId"] = Activity.Current?.TraceId.ToString();
            };
        });
    }
}
