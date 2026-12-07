namespace VerticalSliceArchitecture.API.Features.Auth.GetUser;

public class GetUserResponse
{
    public Guid UserId { get; set; }
    public string? EmailAddress { get; set; }
    public bool Administrator { get; set; }
}
