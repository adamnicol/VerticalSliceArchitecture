namespace VerticalSliceArchitecture.API.Abstractions;

public record PaginatedRequest
{
    public int Page { get; init; }
    public int PageSize { get; init; }
}
