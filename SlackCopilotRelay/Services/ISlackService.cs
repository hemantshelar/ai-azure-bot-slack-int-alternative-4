using SlackNet.Events;

namespace SlackCopilotRelay.Services
{
    public interface ISlackService
    {
        Task<string> HandleEventAsync(EventCallback eventCallback);
        Task<bool> SendMessageAsync(string channel, string text, string? threadTs = null);
        Task<bool> SendMessageWithAttachmentsAsync(string channel, string text, object[]? attachments = null, string? threadTs = null);
    }
}
