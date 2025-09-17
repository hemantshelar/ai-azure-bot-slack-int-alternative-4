# Requirements Checklist: Copilot Studio to Slack Integration

## **Step 1: Gather Requirements**

### **1.1 Copilot Studio Bot Assessment**

**Current Bot Status:**
- [x] **Bot URL Confirmed**: https://copilotstudio.microsoft.com/environments/Default-d71b85a1-bd52-4608-b997-4a1d5cd16f6a/bots/cr734_cluckAdvisor/canvas
- [x] **Bot Name**: cr734_cluckAdvisor
- [x] **Environment**: Default-d71b85a1-bd52-4608-b997-4a1d5cd16f6a
- [x] **Bot Status**: Published and functional (needs verification)
- [ ] **Current Capabilities Documented**: [To be filled]

**Bot Capabilities to Document:**
- [ ] What topics/conversations does the bot handle?
- [x] What types of responses does it provide? (text, cards, attachments, etc.) - rsponse includes text, json adaptive cards
- [x] Does it handle file uploads? - no
- [x] What are the expected conversation flows? - not sure
- [x] Any specific user context or session management requirements? - no as of now.

### **1.2 Azure Subscription and Permissions**

**Azure Access Requirements:**
- [x] **Azure Subscription ID**: cffaa289-ca3b-4126-81da-eb8bc9ef39e9
- [x] **Resource Group**: rg-ai
- [x] **Azure AD Tenant ID**: d71b85a1-bd52-4608-b997-4a1d5cd16f6a
- [x] **Required Permissions**:
  - [x] Owner or Contributor access to Azure subscription
  - [x] Ability to create Azure Bot Service resources
  - [x] Access to Application Insights (optional)
  - [x] Access to Azure Key Vault (for secrets management)

**Current Azure Resources:**
- [x] **Existing Bot Service**: do not exits
- [ ] **Existing App Service**: do not exits
- [ ] **Existing Key Vault**: do not exits

### **1.3 Slack Workspace Setup**

**Slack Admin Access:**
- [x] **Slack Workspace URL**: [slackintco.slack.com]
- [x] **Admin Access Confirmed**: [Yes]
- [x] **App Installation Permissions**: [Yes]
- [x] **Target Channels**: [not sure, but it should be Direct Messages Only]

**Slack App Requirements:**
- [x] **App Name**: [To be decided - e.g., "ai-azure-bot-slack-int-4"]
- [x] **App Description**: [To be written]
- [x] **Required Scopes**: 
  - [x] chat:write - Send messages
  - [x] channels:read - Read channel information
  - [x] groups:read - Read private channel information
  - [x] im:read - Read direct messages
  - [x] im:write - Send direct messages
  - [x] mpim:read - Read group direct messages
  - [x] mpim:write - Send group direct messages
  - [x] users:read - Read user information
  - [x] files:write - Upload files (if needed)

### **1.4 Expected Slack Behaviors**

**Bot Interaction Patterns:**
- [x] **Direct Messages**: Should bot respond to DMs? - Yes
- [x] **Channel Mentions**: Should bot respond when @mentioned in channels? - Yes
- [x] **Thread Responses**: Should bot participate in threaded conversations? Yes
- [x] **File Handling**: Should bot handle file uploads/downloads? Yes
- [x] **Rich Content**: Should bot display cards, buttons, or other rich content? Yes

**User Experience Requirements:**
- [x] **Response Time**: Expected response time (e.g., < 3 seconds) < 10 seconds>
- [x] **Error Handling**: How should errors be communicated to users?  Friendly message
- [x] **Multi-user Support**: How should the bot handle multiple concurrent users? yes
- [x] **Conversation Context**: Should conversations persist across sessions? Yes

### **1.5 Technical Requirements**

**Development Environment:**
- [x] **Development Machine**: Windows (based on your system info)
- [x] **IDE**: I am using cursor but I have visual studio as well
- [x] **.NET Version**: [Specify - recommend .NET 8] .Net 8
- [x] **Local Testing**: ngrok 

**Deployment Requirements:**
- [x] **Target Environment**: Azure App Service/
- [x] **SSL Certificate**: Required for production webhooks, as of now thinking about dev only
- [x] **Domain**: Custom domain or Azure-provided domain  As of now thinking about dev only
- [x] **Monitoring**: Application Insights integration

### **1.6 Security and Compliance**

**Security Requirements:**
- [ ] **Slack Signature Verification**: Required for webhook security
- [ ] **Azure Bot Service Authentication**: App ID and Secret management
- [ ] **HTTPS Only**: All endpoints must use HTTPS
- [ ] **Secret Management**: Azure Key Vault or similar
- [ ] **Rate Limiting**: Protection against abuse

**Compliance Considerations:**
- [ ] **Data Privacy**: How user data is handled and stored
- [ ] **Logging**: What information is logged and retained
- [ ] **Audit Trail**: Requirements for tracking bot interactions

---

## **Action Items for Next Steps:**

1. **Fill in the checklist above** with your specific requirements
2. **Test your Copilot Studio bot** to document its current capabilities
3. **Verify Azure permissions** and gather subscription details
4. **Set up Slack workspace access** and identify target channels
5. **Define expected bot behaviors** in Slack environment

---

## **Questions to Answer:**

1. What is the primary purpose of your CluckAdvisor bot? (This is simple POC to see if we can achieve integration between copilot agent and slack.)
2. What types of conversations does it currently handle? ( basic questions around chickens)
3. Do you have admin access to the Slack workspace where you want to deploy? ( Yes )
4. What Azure subscription will you use for the Bot Service and relay service? cffaa289-ca3b-4126-81da-eb8bc9ef39e9
5. Are there any specific security or compliance requirements for your organization? no not as of now

---

**Next Step**: Once this checklist is completed, we'll move to **Step 2: Create Azure Resources & Connect Copilot Studio**.
