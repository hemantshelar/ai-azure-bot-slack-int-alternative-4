using SlackCopilotRelay.Models;
using SlackCopilotRelay.Services;
using SlackCopilotRelay.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure settings
builder.Services.Configure<SlackSettings>(
    builder.Configuration.GetSection("SlackSettings"));
builder.Services.Configure<BotSettings>(
    builder.Configuration.GetSection("BotSettings"));
builder.Services.Configure<AzureSettings>(
    builder.Configuration.GetSection("AzureSettings"));

// Add HTTP client
builder.Services.AddHttpClient();

// Add custom services
builder.Services.AddScoped<ISlackService, SlackService>();
builder.Services.AddScoped<IBotService, BotService>();
builder.Services.AddScoped<MessageTransformService>();

// Add Application Insights
builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add Slack verification middleware
app.UseMiddleware<SlackVerificationMiddleware>();

app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => new { 
    Status = "Healthy", 
    Timestamp = DateTime.UtcNow,
    Service = "SlackCopilotRelay"
});

app.Run();