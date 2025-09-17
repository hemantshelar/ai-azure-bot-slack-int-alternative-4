# Step 7: Complete Slack App Configuration & Testing

## **Phase 3, Step 7: Slack App Configuration & Webhook Setup**

### **Prerequisites Confirmed ✅**

- ✅ Relay Service: Built and running on `http://localhost:5103`
- ✅ Azure Bot Service: Created with Direct Line channel
- ✅ Copilot Studio: Web app channel configured
- ✅ Slack Workspace: `slackintco.slack.com` with admin access

---

## **Part A: Set Up ngrok for Local Testing**

### **Step 7.1: Install ngrok**

**Download and install ngrok:**

1. **Go to**: https://ngrok.com/download
2. **Download** the Windows version
3. **Extract** to a folder (e.g., `C:\ngrok\`)
4. **Add to PATH** or run from the folder

**Or install via Chocolatey:**

```powershell
choco install ngrok
```

### **Step 7.2: Start ngrok Tunnel**

**Open a new terminal and run:**

```bash
ngrok http 5103
```

**You'll see output like:**

```
Session Status                online
Account                       your-account
Version                       3.x.x
Region                        United States (us)
Latency                       -
Web Interface                 http://127.0.0.1:4040
Forwarding                    https://abc123.ngrok.io -> http://localhost:5103
```

**Copy the HTTPS URL** (e.g., `https://abc123.ngrok.io`) - this is your public webhook URL.

---

## **Part B: Configure Slack App Settings**

### **Step 7.3: Update Slack App Configuration**

**Go to your Slack app**: https://api.slack.com/apps

**1. Basic Information:**

- **App Name**: `CluckAdvisor Bot` (or `ai-azure-bot-slack-int-4`)
- **Description**: `AI-powered chicken advisor bot`
- **Copy the App ID and Signing Secret**

**2. OAuth & Permissions:**

- **Bot Token Scopes** - Add these scopes:
  ```
  chat:write          - Send messages
  channels:read       - Read channel information
  im:read            - Read direct messages
  im:write           - Send direct messages
  users:read         - Read user information
  app_mentions:read  - Read mentions
  ```
- **Install App to Workspace** → Copy the **Bot User OAuth Token** (starts with `xoxb-`)

**3. Event Subscriptions:**

- **Enable Events**: Toggle ON
- **Request URL**: `https://your-ngrok-url.ngrok.io/api/slack/events`
  - Replace `your-ngrok-url` with your actual ngrok URL
  - Click **Verify** - it should show ✅ "Verified"

**4. Subscribe to Bot Events:**

- Add these events:
  ```
  app_mention        - When someone mentions your bot
  message.im         - Direct messages to your bot
  ```

**5. App Home:**

- **Display Name**: `CluckAdvisor`
- **Default Username**: `cluckadvisor`

### **Step 7.4: Save Configuration Values**

**Copy these values for your appsettings.json:**

- **Bot User OAuth Token**: `xoxb-...` (from OAuth & Permissions)
- **Signing Secret**: (from Basic Information)
- **App ID**: (from Basic Information)

---

## **Part C: Update Application Configuration**

### **Step 7.5: Update appsettings.json**

**Update your `SlackCopilotRelay/appsettings.json`:**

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
    "BotToken": "xoxb-your-actual-bot-token",
    "SigningSecret": "your-actual-signing-secret",
    "AppId": "your-actual-app-id"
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

**Replace the placeholder values with your actual:**

1. **Slack Bot Token** (from Step 7.3)
2. **Slack Signing Secret** (from Step 7.3)
3. **Slack App ID** (from Step 7.3)
4. **Direct Line Secret** (from Azure Bot Service)
5. **Copilot Studio Connection String** (from Copilot Studio Web app channel)
6. **Azure Bot App ID & Secret** (from Azure Bot Service)

---

## **Part D: Test the Complete Integration**

### **Step 7.6: Start All Services**

**Terminal 1 - Start ngrok:**

```bash
ngrok http 5103
```

**Terminal 2 - Start the relay service:**

```bash
cd SlackCopilotRelay
dotnet run
```

### **Step 7.7: Test Health Endpoints**

**Test the health endpoints:**

```bash
# Basic health
curl https://your-ngrok-url.ngrok.io/health

# Slack health
curl https://your-ngrok-url.ngrok.io/api/slack/health
```

### **Step 7.8: Test Bot Integration**

**Test the bot integration without Slack:**

```bash
curl -X POST https://your-ngrok-url.ngrok.io/api/slack/test \
  -H "Content-Type: application/json" \
  -d '{"message": "Hello, tell me about chickens"}'
```

**Expected response:**

```json
{
  "conversationId": "abc123",
  "responses": [
    {
      "text": "Hello! I'm CluckAdvisor...",
      "type": "message",
      "attachmentCount": 0
    }
  ]
}
```

---

## **Part E: End-to-End Slack Testing**

### **Step 7.9: Install Bot to Slack**

1. **Go to your Slack workspace**: `slackintco.slack.com`
2. **Find your bot** in the Apps section
3. **Send a direct message**: "Hello, tell me about chickens"
4. **Check for response** from CluckAdvisor

### **Step 7.10: Test Channel Mentions**

1. **Invite the bot** to a test channel: `/invite @cluckadvisor`
2. **Mention the bot**: `@cluckadvisor what do chickens eat?`
3. **Check for response**

### **Step 7.11: Monitor Logs**

**Watch the relay service logs for:**

```
info: SlackCopilotRelay.Controllers.SlackController[0]
      Processing message from user U1234567 in channel C1234567: Hello, tell me about chickens
info: SlackCopilotRelay.Services.BotService[0]
      Started new conversation: abc123-def456
info: SlackCopilotRelay.Services.BotService[0]
      Sent message to bot for conversation abc123-def456
info: SlackCopilotRelay.Controllers.SlackController[0]
      Sent response to Slack channel C1234567
```

---

## **Troubleshooting**

### **Common Issues:**

**1. Webhook Verification Failed:**

- Check ngrok URL is correct in Slack app settings
- Verify signing secret is correct in appsettings.json
- Check ngrok is running and accessible

**2. Bot Not Responding:**

- Check Direct Line secret is correct
- Verify Azure Bot Service is running
- Check Copilot Studio bot is published

**3. Slack App Issues:**

- Verify bot token has correct scopes
- Check bot is installed to workspace
- Ensure event subscriptions are configured

**4. Configuration Issues:**

- Verify all secrets are correctly copied
- Check for trailing spaces in configuration values
- Ensure JSON syntax is valid

---

## **Success Criteria**

✅ **ngrok tunnel** running and accessible  
✅ **Slack app** configured with correct webhook URL  
✅ **Bot responds** to direct messages  
✅ **Bot responds** to channel mentions  
✅ **Logs show** complete message flow  
✅ **Health endpoints** return healthy status

---

## **Next Steps**

Once testing is successful:

1. **Step 8**: Deploy to Azure App Service for production
2. **Step 9**: Configure production domain and SSL
3. **Step 10**: Set up monitoring and alerts
4. **Step 11**: Production Slack app configuration

**Ready to configure your Slack app?** 🎯
