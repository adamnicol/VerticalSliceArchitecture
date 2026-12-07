using VerticalSliceArchitecture.API.Configuration.Caching;

namespace VerticalSliceArchitecture.API.Features.Auth.GetConfig;

internal class GetConfigEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/auth/config", async (
            GetConfigHandler handler, 
            CancellationToken cancellation) =>
        {
            var response = await handler.HandleAsync(cancellation);
            return response.ToResult();
        })
            .AllowAnonymous()
            .CacheOutput(CachePolicy.SharedLongLived);
    }
}