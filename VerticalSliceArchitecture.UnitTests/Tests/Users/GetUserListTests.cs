using VerticalSliceArchitecture.API.Features.Users.GetUserList;
using VerticalSliceArchitecture.Domain.Entities;

namespace VerticalSliceArchitecture.UnitTests.Tests.Users;

public class GetUserListTests
{
    private readonly List<User> users = [
        new User()
        {
            UserId = Guid.NewGuid(),
            EmailAddress = new ("user1@domain.com"),
            PasswordHash = "password"
        },
        new User()
        {
            UserId = Guid.NewGuid(),
            EmailAddress = new ("user2@domain.com"),
            PasswordHash = "password"
        },
        new User()
        {
            UserId = Guid.NewGuid(),
            EmailAddress = new ("user3@domain.com"),
            PasswordHash = "password"
        },
    ];

    [Fact]
    public async Task TestGetUserList()
    {
        var context = DbContextFactory.CreateContext();

        context.Users.AddRange(users);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetUserListHandler(context);
        var request = new GetUserListRequest() { Page = 1, PageSize = 10 };

        var response = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(3, response.Value.Returned);
    }
}
