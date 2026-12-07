using VerticalSliceArchitecture.Infrastructure.Database;
using VerticalSliceArchitecture.Infrastructure.Database.Queries;

namespace VerticalSliceArchitecture.API.Features.Users.GetUserList;

public class GetUserListHandler(DatabaseContext database) : IRequestHandler
{
    public async Task<ErrorOr<GetUserListResponse>> HandleAsync(GetUserListRequest request, CancellationToken cancellation)
    {
        var total = await database.Users.Active().CountAsync(cancellation);
        var users = await database.Users
            .AsNoTracking()
            .Active()
            .OrderBy(user => user.UserId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellation);

        return new GetUserListResponse()
        {
            Results = users.Select(UserDto.Create),
            Total = total,
            Returned = users.Count,
        };
    }
}