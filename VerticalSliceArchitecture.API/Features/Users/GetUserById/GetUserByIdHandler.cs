using VerticalSliceArchitecture.Infrastructure.Database;

namespace VerticalSliceArchitecture.API.Features.Users.GetUserById;

public class GetUserByIdHandler(DatabaseContext database) : IRequestHandler
{
    public async Task<ErrorOr<GetUserByIdResponse?>> HandleAsync(GetUserByIdRequest request, CancellationToken cancellation)
    {
        return await database.Users
            .Where(user => user.UserId == request.UserId)
            .Select(user => new GetUserByIdResponse(user.UserId, user.EmailAddress.Value))
            .FirstOrDefaultAsync(cancellation);
    }
}