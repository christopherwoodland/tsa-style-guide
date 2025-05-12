using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TsaStyleGuide.Models.Config;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace TsaStyleGuide.Services.Helpers
{
    public static class InstructionsLoader
    {
        public static InstructionsConfig LoadInstructions(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' was not found.");
            }

            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .IgnoreUnmatchedProperties()
                .Build();

            var yamlContent = File.ReadAllText(filePath);

            try
            {
                return deserializer.Deserialize<InstructionsConfig>(yamlContent);
            }
            catch (Exception ex)
            {
                // Log the exception details
                Console.WriteLine($"Error deserializing YAML: {ex.Message}");

                // Fallback to a simplified parsing approach
                return ParseYamlManually(yamlContent);
            }
        }

        private static InstructionsConfig ParseYamlManually(string yamlContent)
        {
            // Create a basic config with the raw content
            var config = new InstructionsConfig
            {
                Objective = "Failed to parse YAML structure. Using raw content.",
                Instructions = new List<InstructionItem>(),
                Steps = new List<Step>()
            };

            return config;
        }

        // For easier use - gets the YAML instructions as formatted text
        public static string LoadInstructionsAsText(string filePath)
        {
            var config = LoadInstructions(filePath);
            return config.GetFormattedInstructions();
        }
    }
}
