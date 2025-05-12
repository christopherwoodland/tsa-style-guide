// <copyright file="HephaestusAgentStartup.cs" company="Microsoft">
// Copyright (c) Microsoft. All rights reserved.
// </copyright>

using System.Reflection;
using Azure.AI.Projects;
using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using TsaStyleGuide.Models.Config;
using TsaStyleGuide.Services;


namespace TsaStyleGuide.EntryPoints;

public class TsaAgentStartup
{
    public TsaAgentStartup(IConfiguration configuration)
    {
        Configuration = (IConfigurationRoot)configuration;
    }

    public IConfigurationRoot Configuration { get; set; }

    public void RegisterGeneralAppComponents(IServiceCollection services)
    {
        services.Configure<AIServiceConfig>(Configuration.GetSection("AzureAIService"));
        services.Configure<AgentConfig>(Configuration.GetSection("AgentConfig"));
        services.Configure<AzureOpenAISettings>(Configuration.GetSection("AzureOpenAISettings"));
        services.AddOpenTelemetry().UseAzureMonitor();
        
        // Register Semantic Kernel
        services.AddSingleton(serviceProvider =>
        {
            var aoaiConfig = serviceProvider.GetRequiredService<IOptions<AzureOpenAISettings>>().Value;
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();

            logger.LogInformation("Creating Semantic Kernel at startup");

            IKernelBuilder builder = Kernel.CreateBuilder();
            builder.AddAzureOpenAIChatCompletion(
                aoaiConfig.DeploymentName,
                aoaiConfig.Endpoint,
                new AzureCliCredential());

            return builder.Build();
        });

        // Register ChatCompletionAgent
        services.AddSingleton(serviceProvider =>
        {
            var kernel = serviceProvider.GetRequiredService<Kernel>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();
            // Get the path to instructions.yaml
            string instructionsPath = Path.Combine(AppContext.BaseDirectory, "Config", "agent", "instructions.yaml");

            // Load instructions from the YAML file
            string agentInstructions;
            try
            {
                var instructionsConfig = Services.Helpers.InstructionsLoader.LoadInstructions(instructionsPath);
                agentInstructions = instructionsConfig.GetFormattedInstructions();
                logger.LogInformation("Successfully loaded agent instructions from YAML");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load instructions from YAML file. Using default instructions.");
                agentInstructions = "Failed to load agent instructions. Please check the YAML file configuration.";
            }

            logger.LogInformation("Creating ChatCompletionAgent at startup");

            return new ChatCompletionAgent
            {
                Name = "TsaStyleGuideAgent",
                Instructions = agentInstructions,
                Kernel = kernel
            };
        });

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
        services.AddScoped<TsaAgentServiceSK>();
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
