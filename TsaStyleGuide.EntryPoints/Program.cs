// <copyright file="Program.cs" company="Microsoft">
// Copyright (c) Microsoft. All rights reserved.
// </copyright>

using System.Runtime.CompilerServices;
using System.Threading.RateLimiting;
using TsaStyleGuide.EntryPoints;

// Create the WebApplication builder
var builder = WebApplication.CreateBuilder(args);

// Add performance monitoring
//builder.Services.AddAzureMonitoring();

// Initialize the startup class with the configuration
var startup = new TsaAgentStartup(builder.Configuration);

// Register general components common to all app types
startup.RegisterGeneralAppComponents(builder.Services);

// Register web-specific components
startup.RegisterWebComponents(builder.Services);

// Add controllers and API explorer
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add rate limiting to prevent abuse
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 30,
                QueueLimit = 5,
                Window = TimeSpan.FromMinutes(1)
            });
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// Add output caching where appropriate
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("NoCache", policy => policy.NoCache());
});

// Build the application
var app = builder.Build();

// Configure Swagger for development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply HTTPS redirection and security headers
app.UseHttpsRedirection();
app.UseSecurityHeaders(options => options.AddDefaultSecurityHeaders());

// Apply rate limiting
app.UseRateLimiter();

// Apply caching
app.UseOutputCache();

// Apply startup web configuration (includes Authentication and Authorization)
startup.DoWebStartup(app);

// Configure route endpoints
app.MapControllers();

// Prime the agent asynchronously to not block startup
await startup.PrimeAgentAsync(app.Services);

// Run the application
app.Run();

