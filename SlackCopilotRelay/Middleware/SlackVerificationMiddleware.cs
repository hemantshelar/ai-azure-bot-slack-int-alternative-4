using Microsoft.Extensions.Options;
using SlackCopilotRelay.Models;
using System.Security.Cryptography;
using System.Text;

namespace SlackCopilotRelay.Middleware
{
    public class SlackVerificationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly SlackSettings _slackSettings;
        private readonly ILogger<SlackVerificationMiddleware> _logger;

        public SlackVerificationMiddleware(
            RequestDelegate next,
            IOptions<SlackSettings> slackSettings,
            ILogger<SlackVerificationMiddleware> logger)
        {
            _next = next;
            _slackSettings = slackSettings.Value;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Only verify Slack webhook endpoints
            if (context.Request.Path.StartsWithSegments("/api/slack"))
            {
                if (!await VerifySlackRequestAsync(context))
                {
                    _logger.LogWarning("Slack signature verification failed for request from {RemoteIpAddress}", 
                        context.Connection.RemoteIpAddress);
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }
            }

            await _next(context);
        }

        private async Task<bool> VerifySlackRequestAsync(HttpContext context)
        {
            try
            {
                // Skip verification in development if signing secret is not configured
                if (string.IsNullOrEmpty(_slackSettings.SigningSecret) || 
                    _slackSettings.SigningSecret == "YOUR_SLACK_SIGNING_SECRET")
                {
                    _logger.LogWarning("Slack signature verification skipped - signing secret not configured");
                    return true; // Allow in development
                }

                var timestamp = context.Request.Headers["X-Slack-Request-Timestamp"].FirstOrDefault();
                var signature = context.Request.Headers["X-Slack-Signature"].FirstOrDefault();

                if (string.IsNullOrEmpty(timestamp) || string.IsNullOrEmpty(signature))
                {
                    _logger.LogWarning("Missing Slack headers");
                    return false;
                }

                // Check if request is too old (prevent replay attacks)
                if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() - long.Parse(timestamp) > 300)
                {
                    _logger.LogWarning("Slack request too old");
                    return false;
                }

                // Read request body
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                // Calculate expected signature
                var baseString = $"v0:{timestamp}:{body}";
                var expectedSignature = "v0=" + ComputeHmacSha256(_slackSettings.SigningSecret, baseString);

                return signature == expectedSignature;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying Slack request");
                return false;
            }
        }

        private static string ComputeHmacSha256(string secret, string message)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secret);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            using var hmac = new HMACSHA256(keyBytes);
            var hashBytes = hmac.ComputeHash(messageBytes);
            return Convert.ToHexString(hashBytes).ToLower();
        }
    }
}
