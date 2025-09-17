using Microsoft.Extensions.Options;
using SlackNet.Events;
using SlackCopilotRelay.Models;
using System.Text;
using Newtonsoft.Json;

namespace SlackCopilotRelay.Services
{
    public class SlackService : ISlackService
    {
        private readonly SlackSettings _slackSettings;
        private readonly ILogger<SlackService> _logger;
        private readonly HttpClient _httpClient;

        public SlackService(
            IOptions<SlackSettings> slackSettings,
            ILogger<SlackService> logger,
            HttpClient httpClient)
        {
            _slackSettings = slackSettings.Value;
            _logger = logger;
            _httpClient = httpClient;
            
            // Set up HTTP client with Slack API base URL and authorization
            _httpClient.BaseAddress = new Uri("https://slack.com/api/");
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _slackSettings.BotToken);
        }

        public async Task<string> HandleEventAsync(EventCallback eventCallback)
        {
            try
            {
                _logger.LogInformation("Handling Slack event: {EventType}", eventCallback.Event?.Type);

                // Handle different event types
                switch (eventCallback.Event?.Type)
                {
                    case "message":
                        return await HandleMessageEventAsync(eventCallback);
                    case "app_mention":
                        return await HandleAppMentionEventAsync(eventCallback);
                    default:
                        _logger.LogInformation("Unhandled event type: {EventType}", eventCallback.Event?.Type);
                        return "Event received but not handled";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling Slack event");
                return "Error processing event";
            }
        }

        private Task<string> HandleMessageEventAsync(EventCallback eventCallback)
        {
            // For now, we'll handle this in a simplified way
            // In a full implementation, you'd parse the event properly
            _logger.LogInformation("Processing message event");
            return Task.FromResult("Message processed");
        }

        private Task<string> HandleAppMentionEventAsync(EventCallback eventCallback)
        {
            // For now, we'll handle this in a simplified way
            // In a full implementation, you'd parse the event properly
            _logger.LogInformation("Processing app mention event");
            return Task.FromResult("Mention processed");
        }

        public async Task<bool> SendMessageAsync(string channel, string text, string? threadTs = null)
        {
            try
            {
                var payload = new
                {
                    channel = channel,
                    text = text,
                    thread_ts = threadTs
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("chat.postMessage", content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Successfully sent message to channel {Channel}", channel);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send message to Slack. Status: {StatusCode}, Content: {Content}", 
                        response.StatusCode, errorContent);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message to Slack channel {Channel}", channel);
                return false;
            }
        }

        public async Task<bool> SendMessageWithAttachmentsAsync(string channel, string text, object[]? attachments = null, string? threadTs = null)
        {
            try
            {
                var payload = new
                {
                    channel = channel,
                    text = text,
                    attachments = attachments,
                    thread_ts = threadTs
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("chat.postMessage", content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Successfully sent message with attachments to channel {Channel}", channel);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send message with attachments to Slack. Status: {StatusCode}, Content: {Content}", 
                        response.StatusCode, errorContent);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message with attachments to Slack channel {Channel}", channel);
                return false;
            }
        }
    }
}
