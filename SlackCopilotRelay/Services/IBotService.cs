using Microsoft.Bot.Schema;

namespace SlackCopilotRelay.Services
{
    public interface IBotService
    {
        Task<string> StartConversationAsync();
        Task<IList<Activity>> SendMessageAsync(string conversationId, string message, string userId);
        Task<bool> IsHealthyAsync();
    }
}
