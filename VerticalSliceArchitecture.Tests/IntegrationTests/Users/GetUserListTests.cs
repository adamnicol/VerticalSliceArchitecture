using VerticalSliceArchitecture.API.Features.Users.GetUserList;
using VerticalSliceArchitecture.Domain.Entities;

namespace VerticalSliceArchitecture.Tests.IntegrationTests.Users;

public class GetUserListTests(TestApplicationFactory factory) : IClassFixture<TestApplicationFactory>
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
        using var client = factory.CreateClient();
        using var database = factory.CreateDbContext();

        database.Users.AddRange(users);
        await database.SaveChangesAsync(TestContext.Current.CancellationToken);

        var response = await client.GetAsync<GetUserListResponse>("/users?page=1&pageSize=10");

        Assert.NotNull(response);
        Assert.Equal(3, response.Returned);
    }
}
