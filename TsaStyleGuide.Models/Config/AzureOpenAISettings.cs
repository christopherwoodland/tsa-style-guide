namespace TsaStyleGuide.Models.Config
{
    public class AzureOpenAISettings
    {
        public string Endpoint { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string DeploymentName { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public float Temperature { get; set; } = 0.1f;
        public float TopP { get; set; } = 0.1f;
        public int? MaxTokens { get; set; } = 2000;
    }
}
