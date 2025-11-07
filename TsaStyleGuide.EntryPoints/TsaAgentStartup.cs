// <copyright file="HephaestusAgentStartup.cs" company="Microsoft">
// Copyright (c) Microsoft. All rights reserved.
// </copyright>

using System.Reflection;
using Azure.AI.Projects;
using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using TsaStyleGuide.Models.Config;
using TsaStyleGuide.Services;
using static TsaStyleGuide.Models.TypesAndConstants;


namespace TsaStyleGuide.EntryPoints;

public class TsaAgentStartup
{
    // Cache for agent instructions to avoid repeated file I/O
    private static string? _cachedAgentInstructions;
    private static string? _cachedAgentInstructionsRoi;
    private static string? _cachedAgentInstructionsRoi2;
    private static readonly SemaphoreSlim _agentPrimingSemaphore = new(1, 1);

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
        
        // Add Azure Monitoring with recommended best practices
        services.AddOpenTelemetry().UseAzureMonitor(options =>
        {
            options.ConnectionString = Configuration.GetValue<string>("AzureMonitor:ConnectionString");
        });

        // Register Semantic Kernel as singleton with optimized initialization
        services.AddSingleton(serviceProvider =>
        {
            var aoaiConfig = serviceProvider.GetRequiredService<IOptions<AzureOpenAISettings>>().Value;
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();

            logger.LogInformation("Creating Semantic Kernel at startup");

            IKernelBuilder builder = Kernel.CreateBuilder();
            builder.AddAzureOpenAIChatCompletion(
                aoaiConfig.DeploymentName,
                aoaiConfig.Endpoint,
                aoaiConfig.ApiKey);
            return builder.Build();
        });

        // Register ChatCompletionAgent with cached instructions
        services.AddKeyedSingleton<ChatCompletionAgent>("ROI", (serviceProvider, serviceKey) =>
        {
            var kernel = serviceProvider.GetRequiredService<Kernel>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();
            var aoaiConfig = serviceProvider.GetRequiredService<IOptions<AzureOpenAISettings>>().Value;

            // Load agent instructions only once and cache them
            if (_cachedAgentInstructionsRoi == null)
            {
                string instructionsPath = Path.Combine(AppContext.BaseDirectory, "Config", "agents", "roi.yaml");
                try
                {
                    var instructionsConfig = Services.Helpers.InstructionsLoader.LoadInstructions(instructionsPath);
                    _cachedAgentInstructionsRoi = instructionsConfig.GetFormattedInstructions();
                    logger.LogInformation("Successfully loaded agent instructions from YAML");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to load instructions from YAML file. Using default instructions.");
                    _cachedAgentInstructionsRoi = "Failed to load agent instructions. Please check the YAML file configuration.";
                }
            }

            logger.LogInformation("Creating ChatCompletionAgent at startup");
            var executionSettings = new PromptExecutionSettings
            {
                ExtensionData = new Dictionary<string, object>
                {
                    ["Temperature"] = aoaiConfig.Temperature,
                    ["TopP"] = aoaiConfig.TopP
                }
            };

            // Add max tokens if specified
            if (aoaiConfig.MaxTokens.HasValue)
            {
                executionSettings.ExtensionData["MaxTokens"] = aoaiConfig.MaxTokens.Value;
            }

            return new ChatCompletionAgent
            {
                Name = "TsaStyleGuideRoiAgent",
                Instructions = _cachedAgentInstructionsRoi,
                Arguments = new KernelArguments(executionSettings),
                Kernel = kernel
            };
        });

        // Register ChatCompletionAgent with cached instructions
        services.AddKeyedSingleton<ChatCompletionAgent>("MOA", (serviceProvider, serviceKey) =>
        {
            var kernel = serviceProvider.GetRequiredService<Kernel>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();
            var aoaiConfig = serviceProvider.GetRequiredService<IOptions<AzureOpenAISettings>>().Value;

            // Load agent instructions only once and cache them
            if (_cachedAgentInstructions == null)
            {
                string instructionsPath = Path.Combine(AppContext.BaseDirectory, "Config", "agents", "moa.yaml");
                try
                {
                    var instructionsConfig = Services.Helpers.InstructionsLoader.LoadInstructions(instructionsPath);
                    _cachedAgentInstructions = instructionsConfig.GetFormattedInstructions();
                    logger.LogInformation("Successfully loaded agent instructions from YAML");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to load instructions from YAML file. Using default instructions.");
                    _cachedAgentInstructions = "Failed to load agent instructions. Please check the YAML file configuration.";
                }
            }

            logger.LogInformation("Creating ChatCompletionAgent at startup");
            var executionSettings = new PromptExecutionSettings
            {
                ExtensionData = new Dictionary<string, object>
                {
                    ["Temperature"] = aoaiConfig.Temperature,
                    ["TopP"] = aoaiConfig.TopP
                }
            };

            // Add max tokens if specified
            if (aoaiConfig.MaxTokens.HasValue)
            {
                executionSettings.ExtensionData["MaxTokens"] = aoaiConfig.MaxTokens.Value;
            }
           
            return new ChatCompletionAgent
            {
                Name = "TsaStyleGuideMoaAgent",
                Instructions = _cachedAgentInstructions,
                Arguments = new KernelArguments(executionSettings),
                Kernel = kernel
            };
        });

        // Register ChatCompletionAgent for ROI2 with cached instructions
        services.AddKeyedSingleton<ChatCompletionAgent>("ROI2", (serviceProvider, serviceKey) =>
        {
            var kernel = serviceProvider.GetRequiredService<Kernel>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();
            var aoaiConfig = serviceProvider.GetRequiredService<IOptions<AzureOpenAISettings>>().Value;

            // Load agent instructions only once and cache them
            if (_cachedAgentInstructionsRoi2 == null)
            {
                string instructionsPath = Path.Combine(AppContext.BaseDirectory, "Config", "agents", "roi2.yaml");
                try
                {
                    var instructionsConfig = Services.Helpers.InstructionsLoader.LoadInstructions(instructionsPath);
                    _cachedAgentInstructionsRoi2 = instructionsConfig.GetFormattedInstructions();
                    logger.LogInformation("Successfully loaded ROI2 agent instructions from YAML");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to load ROI2 instructions from YAML file. Using default instructions.");
                    _cachedAgentInstructionsRoi2 = "Failed to load agent instructions. Please check the YAML file configuration.";
                }
            }

            logger.LogInformation("Creating ChatCompletionAgent for ROI2 at startup");
            var executionSettings = new PromptExecutionSettings
            {
                ExtensionData = new Dictionary<string, object>
                {
                    ["Temperature"] = aoaiConfig.Temperature,
                    ["TopP"] = aoaiConfig.TopP
                }
            };

            // Add max tokens if specified
            if (aoaiConfig.MaxTokens.HasValue)
            {
                executionSettings.ExtensionData["MaxTokens"] = aoaiConfig.MaxTokens.Value;
            }
           
            return new ChatCompletionAgent
            {
                Name = "TsaStyleGuideRoi2Agent",
                Instructions = _cachedAgentInstructionsRoi2,
                Arguments = new KernelArguments(executionSettings),
                Kernel = kernel
            };
        });

        // Register AgentsClient as singleton with proper connection
        services.AddSingleton(serviceProvider =>
        {
            var aiServiceConfig = serviceProvider.GetRequiredService<IOptions<AIServiceConfig>>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();

            logger.LogInformation("Creating AgentsClient at startup");
            
            // Use the first configured connection string
            var connectionString = aiServiceConfig.Value.ConnectionString.First().Value.ToString();
            
            // Add proper retry policy with DefaultAzureCredential for better reliability
            return new AgentsClient(connectionString, new DefaultAzureCredential(new DefaultAzureCredentialOptions
            {
                Retry = { MaxRetries = 3, NetworkTimeout = TimeSpan.FromSeconds(30) }
            }));
        });

        // Register Agent as singleton with lazy loading
        services.AddSingleton(serviceProvider =>
        {
            var agentConfig = serviceProvider.GetRequiredService<IOptions<AgentConfig>>();
            var client = serviceProvider.GetRequiredService<AgentsClient>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();

            logger.LogInformation("Retrieving agent with ID: {AgentId} at startup", agentConfig.Value.Id);
            
            // Use GetAwaiter().GetResult() in a singleton registration for startup initialization
            // This is acceptable for application startup only
            var agentResponse = client.GetAgentAsync(agentConfig.Value.Id).GetAwaiter().GetResult();
            logger.LogInformation("Successfully retrieved agent");
            return agentResponse.Value;
        });

        // Register agent services with the appropriate lifecycle
        services.AddScoped<TsaAgentService>();
        services.AddScoped<TsaAgentServiceSemanticKernel>(serviceProvider =>
        {
            var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
            var agent = serviceProvider.GetRequiredKeyedService<ChatCompletionAgent>("MOA");
            return new TsaAgentServiceSemanticKernel(loggerFactory, agent);
        });

        services.AddScoped<TsaAgentServiceRoiSemanticKernel>(serviceProvider =>
        {
            var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
            var agent = serviceProvider.GetRequiredKeyedService<ChatCompletionAgent>("ROI");
            return new TsaAgentServiceRoiSemanticKernel(loggerFactory, agent);
        });

        services.AddScoped<TsaAgentServiceRoi2SemanticKernel>(serviceProvider =>
        {
            var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
            var agent = serviceProvider.GetRequiredKeyedService<ChatCompletionAgent>("ROI2");
            return new TsaAgentServiceRoi2SemanticKernel(loggerFactory, agent);
        });
    }

    public virtual void RegisterWebComponents(IServiceCollection services)
    {
        // Empty by default - override in derived classes
    }

    public void DoGeneralAppStartup(IServiceProvider serviceProvider)
    {
        // Empty by default
    }

    public void DoWebStartup(IApplicationBuilder app)
    {
        // Temporarily disable authentication for development/testing
        // app.UseAuthentication();
        // app.UseAuthorization();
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

    // Prime agent with concurrency control and error handling
    public async Task PrimeAgentAsync(IServiceProvider services)
    {
        // Ensure only one priming operation runs at a time
        await _agentPrimingSemaphore.WaitAsync();
        
        try
        {
            // Create a new scope
            using var scope = services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            
            // Prime the semantic kernel agent
            var semanticKernelAgent = scope.ServiceProvider.GetRequiredService<TsaAgentServiceSemanticKernel>();
            
            logger.LogInformation("Priming Semantic Kernel agent...");
            
            // Simple warming prompt with a timeout
            var warmupPrompt = "This is a warmup message to prime the agent. Please initialize.";
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            
            await semanticKernelAgent.RunAgentConversation(warmupPrompt, TextReturnType.TEXT);
            logger.LogInformation("Semantic Kernel agent primed successfully");
        }
        catch (OperationCanceledException)
        {
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger("AgentPriming");
            logger.LogWarning("Agent priming timed out, but application will continue");
        }
        catch (Exception ex)
        {
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger("AgentPriming");
            logger.LogError(ex, "Error priming agents. The application will continue, but the first request may be slower.");
        }
        finally
        {
            _agentPrimingSemaphore.Release();
        }
    }
}
