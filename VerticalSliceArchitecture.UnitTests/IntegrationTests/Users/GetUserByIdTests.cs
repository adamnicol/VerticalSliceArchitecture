using VerticalSliceArchitecture.API.Features.Users.GetUserById;
using VerticalSliceArchitecture.Domain.Entities;

namespace VerticalSliceArchitecture.Tests.IntegrationTests.Users;

public class GetUserByIdTests(TestApplicationFactory factory) : IClassFixture<TestApplicationFactory>
{
    [Fact]
    public async Task GetUserById()
    {
        var user = new User()
        {
            UserId = Guid.NewGuid(),
            EmailAddress = new("user@domain.com"),
            PasswordHash = "password"
        };

        using var client = factory.CreateClient();
        using var database = factory.CreateDbContext();

        database.Users.Add(user);
        await database.SaveChangesAsync(TestContext.Current.CancellationToken);

        var response = await client.GetAsync<GetUserByIdResponse>($"/users/{user.UserId}");

        Assert.Equal(user.EmailAddress.Value, response?.Email);
    }
}
