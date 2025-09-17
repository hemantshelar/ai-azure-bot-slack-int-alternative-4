using Microsoft.AspNetCore.Mvc;
using SlackCopilotRelay.Models;
using SlackCopilotRelay.Services;
using Newtonsoft.Json;
using System.Collections.Concurrent;

namespace SlackCopilotRelay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SlackController : ControllerBase
    {
        private readonly ISlackService _slackService;
        private readonly IBotService _botService;
        private readonly MessageTransformService _messageTransformService;
        private readonly ILogger<SlackController> _logger;
        
        // In-memory conversation mapping (in production, use a database)
        private static readonly ConcurrentDictionary<string, ConversationMapping> _conversationMappings = new();

        public SlackController(
            ISlackService slackService,
            IBotService botService,
            MessageTransformService messageTransformService,
            ILogger<SlackController> logger)
        {
            _slackService = slackService;
            _botService = botService;
            _messageTransformService = messageTransformService;
            _logger = logger;
        }

        [HttpPost("events")]
        public async Task<IActionResult> HandleSlackEvent([FromBody] SlackEventRequest request)
        {
            try
            {
                _logger.LogInformation("Received Slack event: {EventType}", request.Type);

                // Handle URL verification challenge
                if (request.Type == "url_verification")
                {
                    _logger.LogInformation("Responding to URL verification challenge");
                    return Ok(new { challenge = request.Challenge });
                }

                // Handle event callbacks
                if (request.Type == "event_callback" && request.Event != null)
                {
                    await ProcessSlackEventAsync(request.Event);
                    return Ok();
                }

                _logger.LogWarning("Unhandled Slack event type: {EventType}", request.Type);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling Slack event");
                return StatusCode(500, "Internal server error");
            }
        }

        private async Task ProcessSlackEventAsync(SlackEvent slackEvent)
        {
            try
            {
                // Skip bot messages to avoid loops
                if (!string.IsNullOrEmpty(slackEvent.BotId))
                {
                    _logger.LogDebug("Skipping bot message to avoid loop");
                    return;
                }

                // Skip empty messages
                if (string.IsNullOrWhiteSpace(slackEvent.Text))
                {
                    _logger.LogDebug("Skipping empty message");
                    return;
                }

                _logger.LogInformation("Processing message from user {User} in channel {Channel}: {Text}",
                    slackEvent.User, slackEvent.Channel, slackEvent.Text);

                // Get or create conversation mapping
                var conversationKey = $"{slackEvent.User}_{slackEvent.Channel}";
                var conversationMapping = await GetOrCreateConversationMappingAsync(conversationKey, slackEvent);

                // Clean the message text (remove Slack formatting)
                var cleanText = _messageTransformService.CleanSlackText(slackEvent.Text);

                // Send message to bot and get responses
                var botResponses = await _botService.SendMessageAsync(
                    conversationMapping.BotConversationId, 
                    cleanText, 
                    slackEvent.User);

                // Send bot responses back to Slack
                foreach (var response in botResponses)
                {
                    if (!string.IsNullOrWhiteSpace(response.Text))
                    {
                        var slackMessage = _messageTransformService.ActivityToSlackMessage(
                            response, 
                            slackEvent.Channel, 
                            slackEvent.ThreadTs);

                        if (slackMessage.Attachments?.Any() == true)
                        {
                            await _slackService.SendMessageWithAttachmentsAsync(
                                slackMessage.Channel, 
                                slackMessage.Text, 
                                slackMessage.Attachments, 
                                slackMessage.ThreadTs);
                        }
                        else
                        {
                            await _slackService.SendMessageAsync(
                                slackMessage.Channel, 
                                slackMessage.Text, 
                                slackMessage.ThreadTs);
                        }

                        _logger.LogInformation("Sent response to Slack channel {Channel}", slackEvent.Channel);
                    }
                }

                // Update last activity
                conversationMapping.LastActivity = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Slack event");
                
                // Send error message to user
                await _slackService.SendMessageAsync(
                    slackEvent.Channel,
                    "Sorry, I encountered an error processing your message. Please try again later.",
                    slackEvent.ThreadTs);
            }
        }

        private async Task<ConversationMapping> GetOrCreateConversationMappingAsync(string conversationKey, SlackEvent slackEvent)
        {
            if (_conversationMappings.TryGetValue(conversationKey, out var existingMapping))
            {
                return existingMapping;
            }

            // Create new conversation with bot
            var botConversationId = await _botService.StartConversationAsync();
            
            var newMapping = new ConversationMapping
            {
                SlackUserId = slackEvent.User,
                SlackChannelId = slackEvent.Channel,
                BotConversationId = botConversationId,
                CreatedAt = DateTime.UtcNow,
                LastActivity = DateTime.UtcNow
            };

            _conversationMappings.TryAdd(conversationKey, newMapping);
            
            _logger.LogInformation("Created new conversation mapping: Slack {SlackKey} -> Bot {BotConversationId}",
                conversationKey, botConversationId);

            return newMapping;
        }

        [HttpGet("health")]
        public async Task<IActionResult> HealthCheck()
        {
            try
            {
                var botHealthy = await _botService.IsHealthyAsync();
                
                return Ok(new
                {
                    Status = botHealthy ? "Healthy" : "Degraded",
                    Timestamp = DateTime.UtcNow,
                    BotService = botHealthy ? "Connected" : "Disconnected",
                    ActiveConversations = _conversationMappings.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                return StatusCode(500, new { Status = "Unhealthy", Error = ex.Message });
            }
        }

        [HttpPost("test")]
        public async Task<IActionResult> TestMessage([FromBody] TestMessageRequest request)
        {
            try
            {
                _logger.LogInformation("Testing message: {Message}", request.Message);

                // Create a test conversation
                var conversationId = await _botService.StartConversationAsync();
                
                // Send test message
                var responses = await _botService.SendMessageAsync(conversationId, request.Message, "test-user");
                
                return Ok(new
                {
                    ConversationId = conversationId,
                    Responses = responses.Select(r => new { r.Text, r.Type, AttachmentCount = r.Attachments?.Count ?? 0 })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Test message failed");
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }

    public class TestMessageRequest
    {
        public string Message { get; set; } = string.Empty;
    }
}
