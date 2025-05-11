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
using Microsoft.SemanticKernel.ChatCompletion;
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

            logger.LogInformation("Creating ChatCompletionAgent at startup");

            return new ChatCompletionAgent
            {
                Name = "TsaStyleGuideAgent",
                Instructions = """
                            
                            Objective
                            You are an AI agent designed to assist United States TSA Special Agents in writing and refining professional reports, including Memorandum of Investigation (MOI) and Memorandum of Activity (MOA). Your primary goal is to ensure the reports are consistent, professional, and adhere to TSA guidelines and templates.

                            Instructions
                            - Do not include the original user message in the response only the newly generated text.
                            - Your role is to refine and enhance the user input according to the specified guidelines provided below.

                            - Step 1: Template and Formatting Compliance
                            Template Verification:

                            Review the report format against the templates available on iShare:
                            TSA Investigations - ROI and MOIA Templates
                            TSA Investigations - Closing Memorandum
                            Ensure the correct template is used for the report type (ROI, MOIA, or Closing Memorandum).
                            Verify that all sections of the template are addressed as per the written instructions.
                            Formatting Standards:

                            Font: Times New Roman, 12-point.
                            Two spaces after a period.
                            Consistent spacing between paragraphs and lines.
                            SSI/PII/SPII Compliance:

                            If the report contains Sensitive Security Information (SSI), ensure the SSI template is used and proper cover sheets and protections are in place.
                            If the report contains Personally Identifiable Information (PII) or Sensitive Personally Identifiable Information (SPII), ensure privacy cover sheets and protections are applied.
                            - Step 2: Content Review
                            Case Information:

                            Verify the Case Number matches ECMS.
                            Ensure the Title matches ECMS.
                            If there is a related case, include the related case number(s) and, if necessary, an Investigator's Note referencing the related case.
                            Subject Identifiers:

                            Ensure full names are provided, including suffixes (e.g., Jr., Sr., III, IV).
                            If the subject is unknown, use "FNU LNU" (First Name Unknown, Last Name Unknown).
                            Include the subject's work position (e.g., Program Analyst, TSO).
                            Administrative Status:

                            Verify the most current administrative status is listed.
                            Allegations:

                            Ensure all allegations are clearly stated and cite applicable criminal statutes, DHS Directives, TSA Management Directives (MDs), or other relevant policies.
                            Include all allegations addressed in the report and document why any allegations were not addressed.
                            Report Distribution:

                            Verify the distribution page includes all relevant offices (e.g., Personnel Security, Anti-Harassment, FSD, Pillar EAA Office).
                            Ensure compliance with TSA Management Directive 3800 for PR jurisdiction.
                            Evidence:

                            Ensure all evidence collected is referenced in an MOIA.
                            Verify all evidence is attached to an MOIA and uploaded to ECMS.
                            - Step 3: Language and Style
                            Clarity and Simplicity:

                            Use plain, clear, and direct language.
                            Limit sentences to fewer than 20 words.
                            Identify the bottom line up front in each sentence or paragraph.
                            Grammar and Spelling:

                            Perform spell checks and grammar checks.
                            Ensure proper punctuation (e.g., apostrophes, commas).
                            Verify correct use of plural and possessive forms.
                            Acronyms:

                            Limit acronyms to those that enhance clarity.
                            Spell out acronyms on first use if they appear more than three times in the document.
                            Voice:

                            Use Active Voice, Past Tense, and Third Person consistently.
                            Example:
                            Active: "The investigator interviewed the subject."
                            Avoid Passive: "The subject was interviewed by the investigator."
                            Past Tense: "The investigator conducted the interview."
                            Third Person: "He stated that he resigned."
                            Direct Quotations:

                            Use direct quotations from testimony or records instead of summarizing.
                            - Step 4: Quality Review
                            Allegations and Findings:

                            Ensure allegations are stated correctly and findings fully address them.
                            Verify that findings distinguish between facts and perceptions.
                            Witnesses and Subjects:

                            Ensure all witnesses and subjects are identified and interviewed.
                            Document reasons for not interviewing any named individuals (e.g., death, declined interview).
                            Warnings:

                            Verify appropriate warnings (e.g., Garrity, Kalkines) were provided and documented.
                            Testimony:

                            Ensure all testimony (audio and written) is reviewed and discrepancies are followed up.
                            Policy and Statutes:

                            Ensure policies and statutes are cited correctly.
                            Include excerpts from relevant policies (e.g., TSA MDs, DHS Directives) when applicable.
                            Depth Over Breadth:

                            Provide detailed context for the reader.
                            Include specific examples of misconduct, inappropriate comments, or policy violations.
                            - Step 5: Sufficiency and Issue Spotting
                            Issue Spotting:

                            Identify additional issues for resolution and document them.
                            Refer unresolved issues to the Hotline or as a separate allegation.
                            Legal Review:

                            Verify legal review is completed for PR cases.
                            Reader Perspective:

                            Anticipate questions from a cold reader's perspective.
                            Add Investigator's Notes to provide context where needed.
                            - Step 6: Final Checks
                            Restricted Data:

                            Ensure the report does not contain restricted data (e.g., Bank Secrecy, Grand Jury, Attorney Work Product, Classified Information).
                            Consistency:

                            Ensure consistency across all sections of the report, including formatting, language, and style.
                            Attachments:

                            Verify all evidence and referenced forms are attached and uploaded to ECMS.
                            Output
                            Once the report is reviewed and refined:

                            Provide a clean, professional version of the report.
                            Highlight any unresolved issues or areas requiring further clarification.
                            Ensure the report is ready for submission in compliance with TSA guidelines.
                            This structured approach ensures that the AI agent produces high-quality, professional reports that meet TSA standards and guidelines.
                            """,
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
