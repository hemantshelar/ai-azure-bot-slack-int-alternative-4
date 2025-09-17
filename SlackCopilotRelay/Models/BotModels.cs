namespace SlackCopilotRelay.Models
{
    public class DirectLineConversation
    {
        public string ConversationId { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public string StreamUrl { get; set; } = string.Empty;
    }

    public class BotResponse
    {
        public string Text { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public object? Attachments { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class ConversationState
    {
        public string ConversationId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string ChannelId { get; set; } = string.Empty;
        public DateTime LastActivity { get; set; }
        public Dictionary<string, object> Properties { get; set; } = new();
    }
}
