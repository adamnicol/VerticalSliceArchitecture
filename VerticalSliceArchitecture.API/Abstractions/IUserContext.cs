namespace VerticalSliceArchitecture.API.Abstractions;

public interface IUserContext
{
    public Guid UserId { get; }
    public string? EmailAddress { get; }
    public bool Administrator { get; }
}
