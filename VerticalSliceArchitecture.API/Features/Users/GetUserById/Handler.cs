using VerticalSliceArchitecture.Infrastructure.Database;

namespace VerticalSliceArchitecture.API.Features.Users.GetUserById;

public class Handler(DatabaseContext database) : IRequestHandler
{
    public async Task<ErrorOr<Response?>> HandleAsync(Request request, CancellationToken cancellation)
    {
        return await database.Users
            .Where(u => u.UserId == request.UserId)
            .Select(u => new Response(u.UserId, u.EmailAddress.Value))
            .FirstOrDefaultAsync(cancellation);
    }
}