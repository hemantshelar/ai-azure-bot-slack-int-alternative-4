using Microsoft.Bot.Schema;
using SlackCopilotRelay.Models;
using Newtonsoft.Json;

namespace SlackCopilotRelay.Services
{
    public class MessageTransformService
    {
        public Activity SlackEventToActivity(SlackEvent slackEvent, string conversationId)
        {
            var activity = new Activity
            {
                Type = ActivityTypes.Message,
                Id = Guid.NewGuid().ToString(),
                Timestamp = DateTimeOffset.UtcNow,
                Text = slackEvent.Text,
                From = new ChannelAccount
                {
                    Id = slackEvent.User,
                    Name = slackEvent.User
                },
                Conversation = new ConversationAccount
                {
                    Id = conversationId
                },
                ChannelId = "slack",
                ServiceUrl = "https://slack.com",
                ChannelData = new
                {
                    SlackMessage = new
                    {
                        Channel = slackEvent.Channel,
                        User = slackEvent.User,
                        Ts = slackEvent.Ts,
                        ThreadTs = slackEvent.ThreadTs
                    }
                }
            };

            return activity;
        }

        public SlackMessage ActivityToSlackMessage(Activity activity, string channelId, string? threadTs = null)
        {
            var slackMessage = new SlackMessage
            {
                Channel = channelId,
                Text = activity.Text ?? string.Empty,
                ThreadTs = threadTs
            };

            // Handle attachments/cards if present
            if (activity.Attachments?.Any() == true)
            {
                var attachments = new List<object>();
                
                foreach (var attachment in activity.Attachments)
                {
                    if (attachment.ContentType == "application/vnd.microsoft.card.adaptive")
                    {
                        // Convert Adaptive Card to Slack Block Kit format
                        attachments.Add(ConvertAdaptiveCardToSlackBlocks(attachment));
                    }
                    else if (attachment.ContentType == "application/vnd.microsoft.card.hero")
                    {
                        // Convert Hero Card to Slack attachment
                        attachments.Add(ConvertHeroCardToSlackAttachment(attachment));
                    }
                    else
                    {
                        // Generic attachment handling
                        attachments.Add(new
                        {
                            fallback = attachment.Name ?? "Attachment",
                            title = attachment.Name,
                            text = attachment.Content?.ToString()
                        });
                    }
                }
                
                slackMessage.Attachments = attachments.ToArray();
            }

            return slackMessage;
        }

        private object ConvertAdaptiveCardToSlackBlocks(Attachment attachment)
        {
            // Simplified conversion - in production, you'd want more sophisticated mapping
            try
            {
                var cardContent = JsonConvert.DeserializeObject<dynamic>(attachment.Content?.ToString() ?? "{}");
                
                return new
                {
                    fallback = "Adaptive Card",
                    color = "good",
                    blocks = new[]
                    {
                        new
                        {
                            type = "section",
                            text = new
                            {
                                type = "mrkdwn",
                                text = cardContent?.body?[0]?.text?.ToString() ?? "Card content"
                            }
                        }
                    }
                };
            }
            catch
            {
                return new
                {
                    fallback = "Adaptive Card",
                    text = "Unable to display card content"
                };
            }
        }

        private object ConvertHeroCardToSlackAttachment(Attachment attachment)
        {
            try
            {
                var heroCard = JsonConvert.DeserializeObject<dynamic>(attachment.Content?.ToString() ?? "{}");
                
                return new
                {
                    fallback = heroCard?.title?.ToString() ?? "Hero Card",
                    color = "good",
                    title = heroCard?.title?.ToString(),
                    text = heroCard?.text?.ToString(),
                    image_url = heroCard?.images?[0]?.url?.ToString()
                };
            }
            catch
            {
                return new
                {
                    fallback = "Hero Card",
                    text = "Unable to display card content"
                };
            }
        }

        public string ExtractUserMention(string text)
        {
            // Extract user mentions from Slack format <@U1234567890>
            var mentionPattern = @"<@(\w+)>";
            var match = System.Text.RegularExpressions.Regex.Match(text, mentionPattern);
            return match.Success ? match.Groups[1].Value : string.Empty;
        }

        public string CleanSlackText(string text)
        {
            // Remove Slack formatting and convert to plain text
            return text
                .Replace("&lt;", "<")
                .Replace("&gt;", ">")
                .Replace("&amp;", "&")
                .Trim();
        }
    }
}
