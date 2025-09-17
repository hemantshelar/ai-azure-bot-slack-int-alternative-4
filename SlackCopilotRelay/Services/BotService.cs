using Microsoft.Bot.Connector.DirectLine;
using Microsoft.Extensions.Options;
using SlackCopilotRelay.Models;
using System.Collections.Concurrent;
using BotActivity = Microsoft.Bot.Schema.Activity;
using DirectLineActivity = Microsoft.Bot.Connector.DirectLine.Activity;

namespace SlackCopilotRelay.Services
{
    public class BotService : IBotService
    {
        private readonly BotSettings _botSettings;
        private readonly ILogger<BotService> _logger;
        private readonly HttpClient _httpClient;
        private readonly ConcurrentDictionary<string, DirectLineClient> _directLineClients;
        private readonly ConcurrentDictionary<string, string> _conversationTokens;

        public BotService(
            IOptions<BotSettings> botSettings,
            ILogger<BotService> logger,
            HttpClient httpClient)
        {
            _botSettings = botSettings.Value;
            _logger = logger;
            _httpClient = httpClient;
            _directLineClients = new ConcurrentDictionary<string, DirectLineClient>();
            _conversationTokens = new ConcurrentDictionary<string, string>();
        }

        public async Task<string> StartConversationAsync()
        {
            try
            {
                var directLineClient = new DirectLineClient(_botSettings.DirectLineSecret);
                var conversation = await directLineClient.Conversations.StartConversationAsync();
                
                _logger.LogInformation("Started new conversation: {ConversationId}", conversation.ConversationId);
                
                // Store the client for this conversation
                _directLineClients.TryAdd(conversation.ConversationId, directLineClient);
                _conversationTokens.TryAdd(conversation.ConversationId, conversation.Token ?? _botSettings.DirectLineSecret);
                
                return conversation.ConversationId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start conversation with bot");
                throw;
            }
        }

        public async Task<IList<BotActivity>> SendMessageAsync(string conversationId, string message, string userId)
        {
            try
            {
                if (!_directLineClients.TryGetValue(conversationId, out var directLineClient))
                {
                    _logger.LogWarning("DirectLine client not found for conversation {ConversationId}, creating new one", conversationId);
                    directLineClient = new DirectLineClient(_botSettings.DirectLineSecret);
                    _directLineClients.TryAdd(conversationId, directLineClient);
                }

                // Create activity to send to bot
                var activity = new BotActivity
                {
                    Type = Microsoft.Bot.Schema.ActivityTypes.Message,
                    From = new Microsoft.Bot.Schema.ChannelAccount { Id = userId },
                    Text = message,
                    Locale = "en-US"
                };

                // Send message to bot
                var directLineActivity = new DirectLineActivity
                {
                    Type = activity.Type,
                    From = new Microsoft.Bot.Connector.DirectLine.ChannelAccount { Id = activity.From?.Id, Name = activity.From?.Name },
                    Text = activity.Text,
                    Locale = activity.Locale
                };
                await directLineClient.Conversations.PostActivityAsync(conversationId, directLineActivity);
                _logger.LogInformation("Sent message to bot for conversation {ConversationId}", conversationId);

                // Wait a bit for the bot to respond
                await Task.Delay(1000);

                // Get bot responses
                var activitySet = await directLineClient.Conversations.GetActivitiesAsync(conversationId);
                
                // Filter to get only bot responses that are newer than our message
                var botResponses = activitySet.Activities
                    .Where(a => a.From?.Id != userId && a.Type == "message")
                    .Select(a => new BotActivity
                    {
                        Id = a.Id,
                        Type = Microsoft.Bot.Schema.ActivityTypes.Message,
                        Text = a.Text,
                        From = new Microsoft.Bot.Schema.ChannelAccount { Id = a.From?.Id, Name = a.From?.Name },
                        Timestamp = a.Timestamp,
                        Attachments = a.Attachments?.Select(att => new Microsoft.Bot.Schema.Attachment
                        {
                            ContentType = att.ContentType,
                            Content = att.Content,
                            Name = att.Name
                        }).ToList()
                    })
                    .OrderBy(a => a.Timestamp)
                    .ToList();

                _logger.LogInformation("Received {Count} responses from bot", botResponses.Count);
                
                return botResponses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send message to bot for conversation {ConversationId}", conversationId);
                throw;
            }
        }

        public async Task<bool> IsHealthyAsync()
        {
            try
            {
                // Test connection by creating a temporary conversation
                var directLineClient = new DirectLineClient(_botSettings.DirectLineSecret);
                var conversation = await directLineClient.Conversations.StartConversationAsync();
                
                _logger.LogInformation("Health check successful - created conversation {ConversationId}", conversation.ConversationId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                return false;
            }
        }

        public void Dispose()
        {
            foreach (var client in _directLineClients.Values)
            {
                client?.Dispose();
            }
            _directLineClients.Clear();
            _conversationTokens.Clear();
        }
    }
}
