using VerticalSliceArchitecture.API.Filters;

namespace VerticalSliceArchitecture.API.Extensions;

public static class EndpointExtensions
{
    public static TBuilder WithTimeout<TBuilder>(this TBuilder builder, TimeSpan timeout)
        where TBuilder : IEndpointConventionBuilder
    {
        return (TBuilder)builder.WithRequestTimeout(timeout);
    }

    public static TBuilder RequiresRole<TBuilder>(this TBuilder builder, params string[] roles)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.RequireAuthorization(policy => policy.RequireRole(roles));
    }

    public static RouteHandlerBuilder WithValidation<TRequest>(this RouteHandlerBuilder builder)
    {
        return builder
            .AddEndpointFilter<ValidationFilter<TRequest>>()
            .ProducesValidationProblem();
    }
}
