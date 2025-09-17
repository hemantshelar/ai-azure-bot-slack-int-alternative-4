# Step 2: Create Azure Bot Service & Connect Copilot Studio

## **Phase 1, Step 2: Azure Portal Walkthrough**

### **Prerequisites Confirmed ✅**

- Azure Subscription: `cffaa289-ca3b-4126-81da-eb8bc9ef39e9`
- Resource Group: `rg-ai`
- Tenant ID: `d71b85a1-bd52-4608-b997-4a1d5cd16f6a`
- Copilot Studio Bot: `cr734_cluckAdvisor`

---

## **Part A: Create Azure Bot Service Resource**

### **Step 2.1: Access Azure Portal**

1. **Open browser** and go to: https://portal.azure.com
2. **Sign in** with your Azure account
3. **Verify** you're in the correct subscription: `cffaa289-ca3b-4126-81da-eb8bc9ef39e9`

### **Step 2.2: Create Bot Service Resource**

1. **Click "Create a resource"** (+ icon in top left)
2. **Search for**: `Azure Bot`
3. **Select**: `Azure Bot` (by Microsoft)
4. **Click**: `Create`

### **Step 2.3: Configure Basic Settings (Updated for Current Portal)**

Fill in the **Create an Azure Bot** form:

**Data residency:**

- Select: **Global** ✅

**Pricing:**

- Keep: **Standard** (fine for development)

**Microsoft App ID:**

- **Type of App**: Select **Single Tenant**
- **User-Assigned Managed Identity**: Keep **Single Tenant**
- **Creation type**: Keep **Create new Microsoft App ID** ✅

**Service management reference:**

- Leave **blank**

### **Step 2.4: Continue to Basics Tab**

Click **"Next"** to go to the Basics tab, then fill in:

**Project Details:**

- **Subscription**: `cffaa289-ca3b-4126-81da-eb8bc9ef39e9` ✅
- **Resource Group**: `rg-ai` ✅

**Instance Details:**

- **Bot handle**: `ai-azure-bot-slack-int-4` (must be globally unique)
- **Display name**: `CluckAdvisor Slack Bot`
- **Description**: `Copilot Studio bot integration for Slack via relay service`

### **Step 2.5: Complete Bot Service Creation**

1. **Click**: `Review + create`
2. **Review** all settings
3. **Click**: `Create`

**⏱️ Wait for deployment to complete (2-3 minutes)**

---

## **Part B: Connect Copilot Studio to Azure Bot Service**

### **Step 2.7: Access Your Copilot Studio Bot**

1. **Open**: https://copilotstudio.microsoft.com/environments/Default-d71b85a1-bd52-4608-b997-4a1d5cd16f6a/bots/cr734_cluckAdvisor/canvas
2. **Verify** the bot is published and working

### **Step 2.8: Configure Copilot Studio Web App Channel**

1. In Copilot Studio, **go to**: `Channels`
2. **Click on**: `Web app` channel
3. **Turn on** the Web app channel
4. **Copy** the embed code or endpoint URL provided

### **Step 2.6: Get App Registration Details**

After the Bot Service is created:

1. **Go to your Bot Service** in Azure Portal
2. **Click**: `Configuration` (left menu)
3. **Copy**: The **Microsoft App ID** (you'll need this)
4. **Click**: `Manage` next to Microsoft App ID
5. **Go to**: `Certificates & secrets` → `+ New client secret`
6. **Create secret**: Description: `CluckAdvisor Bot Secret`, Expires: `24 months`
7. **Copy**: The secret **Value** immediately

### **Step 2.7: Enter Connection Details**

You'll need to provide to Copilot Studio:

- **Bot Service Name**: `ai-azure-bot-slack-int-4`
- **App ID**: The Microsoft App ID from Step 2.6
- **App Secret**: The secret value from Step 2.6
- **Tenant ID**: `d71b85a1-bd52-4608-b997-4a1d5cd16f6a`

---

## **Part C: Configure Direct Line Channel**

### **Step 2.10: Access Bot Service in Azure**

1. **Go back to Azure Portal**
2. **Navigate to**: Resource Groups → `rg-ai` → `cluck-advisor-bot`
3. **Click on your Bot Service resource**

### **Step 2.11: Add Direct Line Channel**

1. **In left menu**: Click `Channels`
2. **Click**: `+ Add a channel`
3. **Select**: `Direct Line`
4. **Configure**:
   - **Site name**: `SlackRelayService`
   - **Enable**: ✅ Version 3.0
   - **Enhanced authentication**: Leave unchecked for now
5. **Click**: `Done`

### **Step 2.12: Get Direct Line Secret**

1. **Click on**: `Direct Line` in the channels list
2. **Click**: `Show` next to Secret keys
3. **Copy**: One of the secret keys (you'll need this for the C# relay service)

---

## **Part D: Test the Connection**

### **Step 2.13: Test Bot Service**

1. **In Azure Bot Service**: Click `Test in Web Chat` (left menu)
2. **Send a test message** to verify the connection to Copilot Studio
3. **Verify** you get responses from your CluckAdvisor bot

---

## **Checkpoint: What You Should Have Now**

✅ **Azure Bot Service**: `cluck-advisor-bot` created
✅ **App Registration**: With Client ID and Secret
✅ **Direct Line Channel**: Configured with secret key
✅ **Copilot Studio Connection**: Bot connected to Azure Bot Service
✅ **Test Successful**: Bot responds in Web Chat

## **Information to Save for Next Steps:**

```
Azure Bot Service Name: cluck-advisor-bot
App Registration ID: [Your App ID from Step 2.4]
App Registration Secret: [Your Secret from Step 2.5]
Direct Line Secret: [Your Secret from Step 2.12]
Bot Service Endpoint: https://cluck-advisor-bot.azurewebsites.net/api/messages
```

---

## **Next Step**: Once this is complete, we'll move to **Step 3: Slack Application Setup**

**Ready to proceed?** Let me know when you've completed these steps or if you encounter any issues!
