using VerticalSliceArchitecture.API.Configuration;

namespace VerticalSliceArchitecture.API.Features.Users.CreateUser;

public class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(Constants.MinimumPasswordLength);
    }
}
