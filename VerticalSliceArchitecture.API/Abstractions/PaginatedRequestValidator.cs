using VerticalSliceArchitecture.API.Configuration;

namespace VerticalSliceArchitecture.API.Abstractions;

public sealed class PaginatedRequestValidator : PaginatedRequestValidator<PaginatedRequest>;

public abstract class PaginatedRequestValidator<T> : AbstractValidator<T> where T : PaginatedRequest
{
    public PaginatedRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, Constants.MaximumPageSize);
    }
}