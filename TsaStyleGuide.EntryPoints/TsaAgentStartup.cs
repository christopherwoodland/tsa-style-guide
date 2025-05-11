// <copyright file="HephaestusAgentStartup.cs" company="Microsoft">
// Copyright (c) Microsoft. All rights reserved.
// </copyright>

using System.Reflection;
using Azure.AI.Projects;
using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.Extensions.Options;
using TsaStyleGuide.Models.Config;
using TsaStyleGuide.Services;

namespace TsaStyleGuide.EntryPoints;

public class TsaAgentStartup
{
    public TsaAgentStartup(IConfiguration configuration)
    {
        this.Configuration = (IConfigurationRoot)configuration;
    }

    public IConfigurationRoot Configuration { get; set; }

    public void RegisterGeneralAppComponents(IServiceCollection services)
    {
        services.Configure<AIServiceConfig>(Configuration.GetSection("AzureAIService"));
        services.Configure<AgentConfig>(Configuration.GetSection("AgentConfig"));
        services.AddOpenTelemetry().UseAzureMonitor();

        // Register AgentsClient as singleton
        services.AddSingleton(serviceProvider =>
        {
            var aiServiceConfig = serviceProvider.GetRequiredService<IOptions<AIServiceConfig>>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();

            logger.LogInformation("Creating AgentsClient at startup");
            var connectionString = aiServiceConfig.Value.ConnectionString.First().Value.ToString();
            return new AgentsClient(connectionString, new DefaultAzureCredential());
        });

        // Register Agent as singleton
        services.AddSingleton(serviceProvider =>
        {
            var agentConfig = serviceProvider.GetRequiredService<IOptions<AgentConfig>>();
            var client = serviceProvider.GetRequiredService<AgentsClient>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();

            logger.LogInformation("Retrieving agent with ID: {AgentId} at startup", agentConfig.Value.Id);
            var agentResponse = client.GetAgentAsync(agentConfig.Value.Id).GetAwaiter().GetResult();
            logger.LogInformation("Successfully retrieved agent");
            return agentResponse.Value;
        });

        services.AddScoped<TsaAgentService>();
    }

    public virtual void RegisterWebComponents(IServiceCollection services)
    {
    }

    public void DoGeneralAppStartup(IServiceProvider serviceProvider)
    {
    }

    public void DoWebStartup(IApplicationBuilder app)
    {
        //DoGeneralAppStartup(app.ApplicationServices);
        app.UseAuthentication();
        app.UseAuthorization();
    }

    public void DoWorkerStartup(IServiceProvider serviceProvider)
    {
        throw new NotImplementedException();
    }

    public Assembly[] GetOrleansAssemblies()
    {
        throw new NotImplementedException();
    }

    public void RegisterWorkerComponents(IServiceCollection services)
    {
        throw new NotImplementedException();
    }
}
