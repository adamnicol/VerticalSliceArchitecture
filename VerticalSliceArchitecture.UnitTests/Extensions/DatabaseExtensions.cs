using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VerticalSliceArchitecture.Infrastructure.Database;

namespace VerticalSliceArchitecture.UnitTests.Extensions;

internal static class DatabaseExtensions
{
    internal static DatabaseContext CreateDbContext(this WebApplicationFactory<Program> factory)
    {
        var service = factory.Services.GetRequiredService<IDbContextFactory<DatabaseContext>>();
        return service.CreateDbContext();
    }

    internal static async Task ResetDatabaseAsync(this DatabaseContext context)
    {
        await context.Database.EnsureDeletedAsync(TestContext.Current.CancellationToken);
        await context.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken);
    }
}
