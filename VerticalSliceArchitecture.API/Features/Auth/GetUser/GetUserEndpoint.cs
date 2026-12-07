using VerticalSliceArchitecture.API.Configuration.Caching;

namespace VerticalSliceArchitecture.API.Features.Auth.GetUser;

internal class GetUserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/auth/user", async (
            GetUserHandler handler,
            CancellationToken cancellation) =>
        {
            var response = await handler.HandleAsync(cancellation);
            return response.ToResult();
        })
            .CacheOutput(CachePolicy.PerUser);
    }
}