namespace SlackCopilotRelay.Models
{
    public class SlackEventRequest
    {
        public string Token { get; set; } = string.Empty;
        public string Challenge { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public SlackEvent? Event { get; set; }
    }

    public class SlackEvent
    {
        public string Type { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Ts { get; set; } = string.Empty;
        public string? ThreadTs { get; set; }
        public string? BotId { get; set; }
    }

    public class SlackMessage
    {
        public string Channel { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string? ThreadTs { get; set; }
        public object[]? Attachments { get; set; }
    }

    public class ConversationMapping
    {
        public string SlackUserId { get; set; } = string.Empty;
        public string SlackChannelId { get; set; } = string.Empty;
        public string BotConversationId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime LastActivity { get; set; }
    }
}
