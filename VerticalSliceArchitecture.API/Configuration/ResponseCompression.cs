namespace VerticalSliceArchitecture.API.Configuration;

internal static class ResponseCompression
{
    internal static IServiceCollection AddCompression(this IServiceCollection services)
    {
        return services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });
    }
}
