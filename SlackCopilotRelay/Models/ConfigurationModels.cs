namespace SlackCopilotRelay.Models
{
    public class SlackSettings
    {
        public string BotToken { get; set; } = string.Empty;
        public string SigningSecret { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
    }

    public class BotSettings
    {
        public string DirectLineSecret { get; set; } = string.Empty;
        public string BotId { get; set; } = string.Empty;
        public string CopilotStudioEndpoint { get; set; } = string.Empty;
    }

    public class AzureSettings
    {
        public string AppId { get; set; } = string.Empty;
        public string AppSecret { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
    }
}
