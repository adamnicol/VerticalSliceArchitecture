using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VerticalSliceArchitecture.Infrastructure.Database;

namespace VerticalSliceArchitecture.UnitTests.Common;

public class TestApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string DatabaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            ConfigureDatabase(services);
            ConfigureAuthentication(services);
        });
    }

    private void ConfigureDatabase(IServiceCollection services)
    {
        services.RemoveAll<DatabaseContext>();
        services.RemoveAll<DbContextOptions<DatabaseContext>>();
        services.RemoveAll<IDbContextFactory<DatabaseContext>>();
        services.RemoveAll<IDbContextOptionsConfiguration<DatabaseContext>>();

        services.AddDbContextFactory<DatabaseContext>(options =>
        {
            options.UseInMemoryDatabase(DatabaseName);
        });
    }

    private void ConfigureAuthentication(IServiceCollection services)
    {
        var scheme = TestAuthenticationHandler.SchemeName;

        var auth = services.AddAuthentication(options =>
        {
            options.DefaultScheme = scheme;
            options.DefaultChallengeScheme = scheme;
            options.DefaultAuthenticateScheme = scheme;
        });

        auth.AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(scheme, null);

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder(scheme)
                .RequireAuthenticatedUser()
                .Build();
        });
    }
}