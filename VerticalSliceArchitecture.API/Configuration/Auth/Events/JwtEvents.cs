using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace VerticalSliceArchitecture.API.Configuration.Auth.Events;

public class JwtEvents : JwtBearerEvents
{
    public override Task TokenValidated(TokenValidatedContext context)
    {
        return Task.CompletedTask;
    }
}
