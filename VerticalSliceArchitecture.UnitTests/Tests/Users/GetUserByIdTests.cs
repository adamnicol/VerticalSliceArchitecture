using VerticalSliceArchitecture.API.Features.Users.GetUserById;
using VerticalSliceArchitecture.Domain.Entities;

namespace VerticalSliceArchitecture.UnitTests.Tests.Users;

public class GetUserByIdTests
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

        var context = DbContextFactory.CreateContext();

        context.Users.Add(user);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetUserByIdHandler(context);
        var request = new GetUserByIdRequest(user.UserId);

        var response = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(user.EmailAddress.Value, response.Value?.Email);
    }
}
