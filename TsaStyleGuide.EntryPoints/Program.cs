// <copyright file="Program.cs" company="Microsoft">
// Copyright (c) Microsoft. All rights reserved.
// </copyright>

using TsaStyleGuide.EntryPoints;

// Create the WebApplication builder
var builder = WebApplication.CreateBuilder(args);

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

// Build the application
var app = builder.Build();

// Configure Swagger for development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply HTTPS redirection
app.UseHttpsRedirection();

// Apply startup web configuration (includes Authentication and Authorization)
startup.DoWebStartup(app);

// Configure route endpoints
app.MapControllers();

// Prime the agent by running a simple conversation during startup
await startup.PrimeAgentAsync(app.Services);

// Run the application
app.Run();

