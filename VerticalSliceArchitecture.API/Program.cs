using Serilog;
using VerticalSliceArchitecture.API.Configuration;
using VerticalSliceArchitecture.API.Configuration.Auth;
using VerticalSliceArchitecture.API.Configuration.Caching;
using VerticalSliceArchitecture.API.Configuration.Database;
using VerticalSliceArchitecture.API.Configuration.RateLimiting;
using VerticalSliceArchitecture.API.Configuration.Swagger;

var builder = WebApplication.CreateBuilder(args);

var config = builder.Configuration;
var services = builder.Services;

services.AddEndpoints();
services.AddEndpointsApiExplorer();
services.AddDependencies();
services.AddDatabases();
services.AddAuthentication(config);
services.AddAuthorization();
services.AddRequestTimeouts();
services.AddErrorConfiguration();
services.AddLoggingConfiguration();
services.AddHealthCheckConfiguration();
services.AddSettings();
services.AddCompression();
services.AddCachePolicies();
services.AddRateLimiters();
services.AddSwagger(config);
services.AddForwardedHeaders(config);
services.AddHttpContextAccessor();

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePages();
app.UseSerilogRequestLogging();
app.UseSecurityHeaders();
app.UseRequestTimeouts();
app.UseMaintenanceMode();
app.UseCsrfProtection();
app.UseCompression();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapHealthChecks();
app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();
app.MapFeatureEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.RunMigrations();
}

app.Run();