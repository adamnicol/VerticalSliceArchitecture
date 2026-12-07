using Microsoft.AspNetCore.Identity;
using VerticalSliceArchitecture.Domain.Entities;
using VerticalSliceArchitecture.Infrastructure.Database;

namespace VerticalSliceArchitecture.API.Features.Users.CreateUser;

public class CreateUserHandler(
    DatabaseContext database, 
    IPasswordHasher<User> hasher, 
    ILogger<CreateUserHandler> logger) : IRequestHandler
{
    public async Task<ErrorOr<Created>> HandleAsync(CreateUserRequest request, CancellationToken cancellation)
    {
        var email = new EmailAddress(request.Email);

        if (await database.Users.AnyAsync(user => user.EmailAddress == email, cancellation))
        {
            return Error.Conflict();
        }

        var user = new User()
        {
            UserId = Guid.NewGuid(),
            EmailAddress = email,
        };

        user.PasswordHash = hasher.HashPassword(user, request.Password);

        database.Users.Add(user);
        await database.SaveChangesAsync(cancellation);

        logger.LogInformation("New account created for {Email}", email);

        return Result.Created;
    }
}
