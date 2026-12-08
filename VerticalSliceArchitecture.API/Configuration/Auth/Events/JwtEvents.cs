using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace VerticalSliceArchitecture.API.Configuration.Auth.Events;

public class JwtEvents(ILogger<JwtEvents> logger) : JwtBearerEvents
{
    public override Task AuthenticationFailed(AuthenticationFailedContext context)
    {
        logger.LogInformation("Authentication failed: {Message}", context.Exception.Message);

        return Task.CompletedTask;
    }
}
