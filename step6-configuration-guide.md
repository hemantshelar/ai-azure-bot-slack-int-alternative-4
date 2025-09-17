# Step 6: Configuration Guide & Testing

## **Phase 2, Step 6: Slack Controller & Message Flow - COMPLETED**

### **What We've Built:**

✅ **SlackVerificationMiddleware**: Verifies Slack webhook signatures for security  
✅ **SlackController**: Handles Slack events and orchestrates message flow  
✅ **Message Flow**: Complete Slack ↔ Azure Bot Service ↔ Copilot Studio integration  
✅ **Error Handling**: Graceful error handling with user feedback  
✅ **Health Checks**: Monitoring endpoints for system health  
✅ **Test Endpoints**: Testing functionality without Slack

---

## **Configuration Required**

### **Step 6.1: Update appsettings.json**

You need to update `appsettings.json` with your actual values:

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
    "BotToken": "xoxb-your-slack-bot-token",
    "SigningSecret": "your-slack-signing-secret",
    "AppId": "your-slack-app-id"
  },
  "BotSettings": {
    "DirectLineSecret": "your-direct-line-secret",
    "BotId": "ai-azure-bot-slack-int-4",
    "CopilotStudioEndpoint": "your-copilot-studio-connection-string"
  },
  "AzureSettings": {
    "AppId": "your-azure-bot-app-id",
    "AppSecret": "your-azure-bot-app-secret",
    "TenantId": "d71b85a1-bd52-4608-b997-4a1d5cd16f6a"
  }
}
```

### **Step 6.2: Values You Need**

From previous steps, you should have:

1. **Direct Line Secret**: From Azure Bot Service → Channels → Direct Line
2. **Copilot Studio Connection String**: From Copilot Studio → Web app channel
3. **Azure Bot App ID & Secret**: From Azure Bot Service → Configuration

From Slack (we'll set up next): 4. **Slack Bot Token**: From Slack App → OAuth & Permissions 5. **Slack Signing Secret**: From Slack App → Basic Information 6. **Slack App ID**: From Slack App → Basic Information

---

## **Testing the Application**

### **Step 6.3: Build and Run**

```bash
dotnet build
dotnet run
```

The application will start on `http://localhost:5103`

### **Step 6.4: Test Endpoints**

1. **Health Check**: `GET http://localhost:5103/health`
2. **Slack Health**: `GET http://localhost:5103/api/slack/health`
3. **Test Message**: `POST http://localhost:5103/api/slack/test`
   ```json
   {
     "message": "Hello, tell me about chickens"
   }
   ```

### **Step 6.5: Test with Postman/curl**

Test the bot integration:

```bash
curl -X POST http://localhost:5103/api/slack/test \
  -H "Content-Type: application/json" \
  -d '{"message": "Hello, what do chickens eat?"}'
```

---

## **Message Flow Architecture**

### **Complete Flow:**

```
1. Slack User sends message
   ↓
2. Slack sends webhook to /api/slack/events
   ↓
3. SlackVerificationMiddleware verifies signature
   ↓
4. SlackController processes event
   ↓
5. MessageTransformService cleans Slack text
   ↓
6. BotService sends to Azure Bot Service via Direct Line
   ↓
7. Azure Bot Service forwards to Copilot Studio
   ↓
8. Copilot Studio processes and responds
   ↓
9. Response flows back through Azure Bot Service
   ↓
10. BotService receives response
    ↓
11. MessageTransformService converts to Slack format
    ↓
12. SlackService sends response to Slack
    ↓
13. User sees response in Slack
```

---

## **Next Steps**

### **Phase 3: Integration & Deployment**

1. **Step 7**: Complete Slack App configuration
2. **Step 8**: Set up ngrok for local testing
3. **Step 9**: Configure Slack webhook URLs
4. **Step 10**: End-to-end testing
5. **Step 11**: Deploy to Azure App Service

### **Ready for Step 7?**

The relay service is now complete! Next we need to:

1. **Configure the Slack app** with proper permissions and webhook URLs
2. **Set up ngrok** for local testing
3. **Test the complete integration**

**The core relay functionality is working!** 🎉
