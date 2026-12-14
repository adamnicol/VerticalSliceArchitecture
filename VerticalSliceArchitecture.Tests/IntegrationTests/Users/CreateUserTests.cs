using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VerticalSliceArchitecture.API.Features.Users.CreateUser;
using VerticalSliceArchitecture.Domain.Entities;

namespace VerticalSliceArchitecture.Tests.IntegrationTests.Users;

public class CreateUserTests(TestApplicationFactory factory) : IClassFixture<TestApplicationFactory>
{
    [Fact]
    public async Task CreateUser()
    {
        using var client = factory.CreateClient();
        using var database = factory.CreateDbContext();

        var request = new CreateUserRequest("user@domain.com", "password");

        await client.PostAsync("/users", request);

        var users = await database.Users.ToListAsync(TestContext.Current.CancellationToken);

        var user = Assert.Single(users);

        Assert.NotNull(user.PasswordHash);
        Assert.NotEqual(request.Password, user.PasswordHash);

        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        Assert.Equal(PasswordVerificationResult.Success, result);
    }
}