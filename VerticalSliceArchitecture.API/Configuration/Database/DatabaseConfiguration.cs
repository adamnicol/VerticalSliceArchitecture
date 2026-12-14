using Microsoft.Extensions.Options;
using VerticalSliceArchitecture.Infrastructure.Database;
using VerticalSliceArchitecture.Infrastructure.Database.Interceptors;

namespace VerticalSliceArchitecture.API.Configuration.Database;

internal static class DatabaseConfiguration
{
    internal static IServiceCollection AddDatabases(this IServiceCollection services)
    {
        return AddDefaultDatabase(services);
    }

    private static IServiceCollection AddDefaultDatabase(this IServiceCollection services) 
    {
        return services.AddDbContextFactory<DatabaseContext>((sp, options) =>
        {
            var connectionStrings = sp.GetRequiredService<IOptions<ConnectionStrings>>();

            options.UseSqlServer(connectionStrings.Value.DefaultConnection, settings =>
            {
                settings.EnableRetryOnFailure(
                    maxRetryCount: 2,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null);

                settings.MigrationsAssembly(typeof(DatabaseContext).Assembly);
            });

            options.AddInterceptors(new SoftDeleteInterceptor());
            options.AddInterceptors(new AuditInterceptor());
        });
    }

    internal static WebApplication RunMigrations(this WebApplication app)
    {
        if (!app.Environment.IsEnvironment("Testing"))
        {
            using var scope = app.Services.CreateScope();
            {
                var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
                context.Database.Migrate();
            }
        }

        return app;
    }
}
