namespace TsaStyleGuide.Models
{
    public class AgentConversationRequest
    {
        public string Message { get; set; } = string.Empty;

        public TypesAndConstants.TextReturnType TextReturnType { get; set; } = TypesAndConstants.TextReturnType.TEXT;
    }
}
