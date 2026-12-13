using VerticalSliceArchitecture.API.Configuration.Auth;

namespace VerticalSliceArchitecture.API.Features.Users.GetUserList;

public class GetUserListEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/users", async (
            [AsParameters] GetUserListRequest request,
            GetUserListHandler handler,
            CancellationToken cancellation) =>
        {
            var response = await handler.HandleAsync(request, cancellation);
            return response.ToResult();
        })
            .WithValidation<PaginatedRequest>()
            .RequiresRole(UserRoles.Administrator);
    }
}