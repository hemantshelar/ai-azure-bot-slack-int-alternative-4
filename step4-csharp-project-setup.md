# Step 4: C# ASP.NET Core Project Setup

## **Phase 2, Step 4: Project Structure Setup**

### **Prerequisites Confirmed ✅**

- ✅ Azure Bot Service: `ai-azure-bot-slack-int-4` created
- ✅ Direct Line Channel: Configured with secret
- ✅ Copilot Studio: Web app channel active with connection string
- ✅ Development Environment: Windows, .NET 8, Visual Studio/Cursor

---

## **Part A: Create ASP.NET Core Project**

### **Step 4.1: Create New Project**

**Using Visual Studio:**

1. **Open Visual Studio**
2. **Create a new project**
3. **Select**: `ASP.NET Core Web API`
4. **Project name**: `SlackCopilotRelay`
5. **Location**: Your workspace directory
6. **Framework**: `.NET 8.0`
7. **Authentication**: None
8. **Configure for HTTPS**: ✅ Yes
9. **Enable OpenAPI support**: ✅ Yes
10. **Use controllers**: ✅ Yes

**Using Command Line:**

```bash
cd C:\Users\User\code\mygithub\ai-azure-bot-slack-int-alternative-4
dotnet new webapi -n SlackCopilotRelay --framework net8.0
cd SlackCopilotRelay
```

---

## **Part B: Install Required NuGet Packages**

### **Step 4.2: Add NuGet Packages**

**Using Package Manager Console:**

```powershell
Install-Package Microsoft.Bot.Builder
Install-Package Microsoft.Bot.Builder.Integration.AspNet.Core
Install-Package Microsoft.Bot.Connector.DirectLine
Install-Package SlackNet.AspNetCore
Install-Package Microsoft.Extensions.Http
Install-Package Newtonsoft.Json
Install-Package Microsoft.ApplicationInsights.AspNetCore
```

**Using .NET CLI:**

```bash
dotnet add package Microsoft.Bot.Builder
dotnet add package Microsoft.Bot.Builder.Integration.AspNet.Core
dotnet add package Microsoft.Bot.Connector.DirectLine
dotnet add package SlackNet.AspNetCore
dotnet add package Microsoft.Extensions.Http
dotnet add package Newtonsoft.Json
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

---

## **Part C: Project Structure Setup**

### **Step 4.3: Create Folder Structure**

Create these folders in your project:

```
SlackCopilotRelay/
├── Controllers/
│   ├── SlackController.cs
│   └── HealthController.cs
├── Services/
│   ├── ISlackService.cs
│   ├── SlackService.cs
│   ├── IBotService.cs
│   ├── BotService.cs
│   └── MessageTransformService.cs
├── Models/
│   ├── SlackModels.cs
│   ├── BotModels.cs
│   └── ConfigurationModels.cs
├── Middleware/
│   └── SlackVerificationMiddleware.cs
└── Configuration/
    └── ServiceConfiguration.cs
```

### **Step 4.4: Update appsettings.json**

Replace the contents of `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "SlackSettings": {
    "BotToken": "YOUR_SLACK_BOT_TOKEN",
    "SigningSecret": "YOUR_SLACK_SIGNING_SECRET",
    "AppId": "YOUR_SLACK_APP_ID"
  },
  "BotSettings": {
    "DirectLineSecret": "YOUR_DIRECT_LINE_SECRET",
    "BotId": "ai-azure-bot-slack-int-4",
    "CopilotStudioEndpoint": "YOUR_COPILOT_STUDIO_CONNECTION_STRING"
  },
  "AzureSettings": {
    "AppId": "YOUR_AZURE_BOT_APP_ID",
    "AppSecret": "YOUR_AZURE_BOT_APP_SECRET",
    "TenantId": "d71b85a1-bd52-4608-b997-4a1d5cd16f6a"
  }
}
```

---

## **Part D: Basic Configuration Setup**

### **Step 4.5: Create Configuration Models**

Create `Models/ConfigurationModels.cs`:

```csharp
namespace SlackCopilotRelay.Models
{
    public class SlackSettings
    {
        public string BotToken { get; set; } = string.Empty;
        public string SigningSecret { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
    }

    public class BotSettings
    {
        public string DirectLineSecret { get; set; } = string.Empty;
        public string BotId { get; set; } = string.Empty;
        public string CopilotStudioEndpoint { get; set; } = string.Empty;
    }

    public class AzureSettings
    {
        public string AppId { get; set; } = string.Empty;
        public string AppSecret { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
    }
}
```

### **Step 4.6: Update Program.cs**

Replace `Program.cs` content:

```csharp
using SlackCopilotRelay.Models;
using SlackCopilotRelay.Services;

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

// Add custom services (we'll create these next)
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
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => "Healthy");

app.Run();
```

---

## **Part E: Create Basic Health Controller**

### **Step 4.7: Create HealthController**

Create `Controllers/HealthController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace SlackCopilotRelay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Service = "SlackCopilotRelay"
            });
        }
    }
}
```

---

## **Checkpoint: Basic Project Setup Complete**

At this point you should have:
✅ **ASP.NET Core Web API project** created
✅ **Required NuGet packages** installed
✅ **Folder structure** organized
✅ **Configuration models** defined
✅ **Basic Program.cs** setup
✅ **Health endpoint** working

## **Test the Basic Setup:**

1. **Build the project**: `dotnet build`
2. **Run the project**: `dotnet run`
3. **Test health endpoint**: Navigate to `https://localhost:7xxx/health`
4. **Check Swagger**: Navigate to `https://localhost:7xxx/swagger`

---

## **Next Steps:**

Once the basic project is working:

1. **Step 5**: Implement core services (SlackService, BotService)
2. **Step 6**: Create message transformation logic
3. **Step 7**: Add Slack webhook handling
4. **Step 8**: Integrate with Azure Bot Service via Direct Line

**Ready to create the project?** Let me know when you have the basic setup working!
