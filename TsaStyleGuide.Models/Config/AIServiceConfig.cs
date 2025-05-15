namespace TsaStyleGuide.Models.Config
{
    public class AIServiceConfig
    {
        public required Dictionary<string, string> ConnectionString { get; set; }
        public required HashSet<string> ConfigVersions { get; set; }
        public bool UsePredefineAgents { get; set; }
        public bool EnableAgentCleanUp { get; set; }
        public bool EnableThreadUserValidation { get; set; }

        public required List<string> InternalTenants { get; set; }
    }
}
