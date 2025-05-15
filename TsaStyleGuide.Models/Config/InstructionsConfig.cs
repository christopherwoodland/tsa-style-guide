using System.Collections.Generic;

namespace TsaStyleGuide.Models.Config
{
    public class InstructionItem
    {
        // For simple string instructions in the YAML
        private string _value;

        // Constructor
        public InstructionItem(string value)
        {
            _value = value;
        }

        // Implicit conversion from string to InstructionItem
        public static implicit operator InstructionItem(string value)
        {
            return new InstructionItem(value);
        }

        // Implicit conversion from InstructionItem to string
        public static implicit operator string(InstructionItem item)
        {
            return item._value;
        }

        // Override ToString to return the instruction text
        public override string ToString()
        {
            return _value;
        }
    }

    public class InstructionsConfig
    {
        public required string Objective { get; set; }
        public required List<InstructionItem> Instructions { get; set; }
        public required List<Step> Steps { get; set; }

        // Helper method to format instructions as text
        public string GetFormattedInstructions()
        {
            var result = Objective + "\n\n";

            // Format basic instructions
            if (Instructions != null && Instructions.Count > 0)
            {
                result += "Instructions:\n";
                foreach (var instruction in Instructions)
                {
                    result += $"- {instruction}\n";
                }
                result += "\n";
            }

            // Format steps
            if (Steps != null && Steps.Count > 0)
            {
                foreach (var step in Steps)
                {
                    result += $"{step.Title}\n";

                    foreach (var content in step.Content)
                    {
                        result += $"  - {content}\n";
                    }

                    result += "\n";
                }
            }

            return result;
        }
    }

    public class Step
    {
        public string Title { get; set; }
        public List<string> Content { get; set; }
    }
}
