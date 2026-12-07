using VerticalSliceArchitecture.API.Configuration.Caching;

namespace VerticalSliceArchitecture.API.Features.Users.GetUserById;

public class GetUserByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/users/{id}", async (
            Guid id,
            GetUserByIdHandler handler,
            CancellationToken cancellation) =>
        {
            var request = new GetUserByIdRequest(id);
            var response = await handler.HandleAsync(request, cancellation);

            return response.ToResult();
        })
            .CacheOutput(CachePolicy.Shared);
    }
}