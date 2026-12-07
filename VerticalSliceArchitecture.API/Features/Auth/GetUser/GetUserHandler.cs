namespace VerticalSliceArchitecture.API.Features.Auth.GetUser;

public class GetUserHandler(IUserContext user) : IRequestHandler
{
    public async Task<ErrorOr<GetUserResponse>> HandleAsync(CancellationToken cancellation)
    {
        return new GetUserResponse()
        {
            UserId = user.UserId,
            EmailAddress = user.EmailAddress,
            Administrator = user.Administrator,
        };
    }
}
