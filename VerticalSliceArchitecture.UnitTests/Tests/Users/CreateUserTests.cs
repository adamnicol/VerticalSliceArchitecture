using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VerticalSliceArchitecture.API.Features.Users.CreateUser;
using VerticalSliceArchitecture.Domain.Entities;

namespace VerticalSliceArchitecture.UnitTests.Tests.Users;

public class CreateUserTests
{
    [Fact]
    public async Task CreateUser()
    {
        var context = DbContextFactory.CreateContext();
        var logger = LoggerFactory.CreateLogger<CreateUserHandler>();
        var hasher = new PasswordHasher<User>();

        var handler = new CreateUserHandler(context, hasher, logger);
        var request = new CreateUserRequest("user@domain.com", "password");

        var response = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        Assert.True(response.IsSuccess);

        var users = await context.Users.ToListAsync(TestContext.Current.CancellationToken);

        var user = Assert.Single(users);

        Assert.NotNull(user.PasswordHash);
        Assert.NotEqual(request.Password, user.PasswordHash);

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        Assert.Equal(PasswordVerificationResult.Success, result);
    }
}