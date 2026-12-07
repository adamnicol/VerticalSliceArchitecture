namespace VerticalSliceArchitecture.API.Features.Users.CreateUser;

public class CreateUserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/users", async (
            CreateUserRequest request,
            CreateUserHandler handler,
            CancellationToken cancellation) =>
        {
            var response = await handler.HandleAsync(request, cancellation);
            return response.ToResult();
        })
            .WithValidation<CreateUserRequest>()
            .AllowAnonymous();
    }
}