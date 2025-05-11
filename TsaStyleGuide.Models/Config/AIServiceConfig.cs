namespace TsaStyleGuide.Models.Config
{
    public class AIServiceConfig
    {
        public Dictionary<string, string> ConnectionString { get; set; }
        public HashSet<string> ConfigVersions { get; set; }
        public bool UsePredefineAgents { get; set; }
        public bool EnableAgentCleanUp { get; set; }
        public bool EnableThreadUserValidation { get; set; }

        public List<string> InternalTenants { get; set; }
    }
}
