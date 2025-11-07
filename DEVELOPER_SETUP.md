# Developer Setup Guide

## ?? Secure Configuration Setup

This project uses Azure services that require API keys and connection strings. **Never commit secrets to git!**

---

## Quick Start - Local Development

### Option 1: User Secrets (Recommended for Local Development)

1. **Initialize User Secrets:**
```bash
cd TsaStyleGuide.EntryPoints
dotnet user-secrets init
```

2. **Set Your Secrets:**
```bash
# Azure OpenAI
dotnet user-secrets set "AzureOpenAISettings:Endpoint" "https://your-endpoint.openai.azure.com/"
dotnet user-secrets set "AzureOpenAISettings:ApiKey" "your-api-key-here"
dotnet user-secrets set "AzureOpenAISettings:DeploymentName" "gpt-4.1"

# Application Insights
dotnet user-secrets set "AzureMonitor:ConnectionString" "your-connection-string"

# Azure AI Agent
dotnet user-secrets set "AgentConfig:Id" "your-agent-id"

# Azure ML Service
dotnet user-secrets set "AzureAIService:ConnectionString:local-" "your-connection-string"
```

3. **Verify Secrets:**
```bash
dotnet user-secrets list
```

### Option 2: Environment Variables

Create a file named `.env` in the solution root (already gitignored):

```env
AZURE_OPENAI_ENDPOINT=https://your-endpoint.openai.azure.com/
AZURE_OPENAI_API_KEY=your-api-key-here
AZURE_OPENAI_DEPLOYMENT=gpt-4.1
APPLICATION_INSIGHTS_CONNECTION_STRING=your-connection-string
AGENT_ID=your-agent-id
```

### Option 3: appsettings.json (Local Only - Not Committed)

```bash
# Copy the template
cp TsaStyleGuide.EntryPoints/appsettings.json.example TsaStyleGuide.EntryPoints/appsettings.json

# Edit the file and replace placeholders with your actual values
# This file is gitignored and will NOT be committed
```

---

## ?? Production/Azure Deployment

### Use Azure Key Vault

1. **Create Key Vault:**
```bash
az keyvault create \
  --name <your-keyvault-name> \
  --resource-group <your-resource-group> \
  --location eastus2
```

2. **Add Secrets:**
```bash
az keyvault secret set --vault-name <your-keyvault-name> \
  --name "AzureOpenAI-ApiKey" \
  --value "<your-api-key>"

az keyvault secret set --vault-name <your-keyvault-name> \
  --name "ApplicationInsights-ConnectionString" \
  --value "<your-connection-string>"
```

3. **Grant Access to App Service:**
```bash
# Enable managed identity on your App Service first, then:
az keyvault set-policy \
  --name <your-keyvault-name> \
  --object-id <app-service-managed-identity-object-id> \
  --secret-permissions get list
```

4. **Reference in Application:**

The application should be configured to read from Key Vault. Update `Program.cs`:

```csharp
if (builder.Environment.IsProduction())
{
    var keyVaultName = builder.Configuration["KeyVaultName"];
    var keyVaultUri = new Uri($"https://{keyVaultName}.vault.azure.com/");
    
    builder.Configuration.AddAzureKeyVault(
        keyVaultUri,
        new DefaultAzureCredential());
}
```

---

## ?? Configuration Values Needed

### Required Settings

| Setting | Description | Where to Get It |
|---------|-------------|-----------------|
| `AzureOpenAISettings:Endpoint` | Azure OpenAI service endpoint | Azure Portal ? OpenAI Resource ? Keys and Endpoint |
| `AzureOpenAISettings:ApiKey` | API key for Azure OpenAI | Azure Portal ? OpenAI Resource ? Keys and Endpoint |
| `AzureOpenAISettings:DeploymentName` | Model deployment name | Azure Portal ? OpenAI Resource ? Deployments |
| `AzureMonitor:ConnectionString` | Application Insights connection | Azure Portal ? Application Insights ? Properties |
| `AgentConfig:Id` | Azure AI Agent ID | From your AI agent setup |
| `AzureAIService:ConnectionString` | Azure ML connection string | Azure Portal ? ML Workspace |

### Optional Settings

| Setting | Default | Description |
|---------|---------|-------------|
| `AzureOpenAISettings:Temperature` | 0.1 | Model temperature (0-2) |
| `AzureOpenAISettings:TopP` | 1.0 | Nucleus sampling parameter |
| `AzureOpenAISettings:MaxTokens` | 3000 | Maximum tokens per response |

---

## ? Security Checklist

Before you start development:

- [ ] Never commit `appsettings.json` with real values
- [ ] Use User Secrets or Environment Variables for local dev
- [ ] Use Azure Key Vault for production
- [ ] Verify `.gitignore` is excluding secrets
- [ ] Test that secrets are not in git: `git status` should not show `appsettings.json`
- [ ] If you accidentally commit secrets, follow `SECURITY_ALERT.md` immediately

---

## ?? Running the Application

After setting up your secrets:

```bash
# Restore dependencies
dotnet restore

# Build
dotnet build

# Run
cd TsaStyleGuide.EntryPoints
dotnet run
```

The application will be available at:
- `https://localhost:7000` (HTTPS)
- `http://localhost:5000` (HTTP)

---

## ?? API Endpoints

### MOA/MOI Endpoint
- **POST** `/api/agent/sk/moa/stream`
- Generates Memorandum of Interview/Activity (cover sheet, 1-2 paragraphs)

### ROI Endpoint
- **POST** `/api/agent/sk/roi/stream`
- Generates Report of Investigation (comprehensive report)

### ROI2 Endpoint
- **POST** `/api/agent/sk/roi2/stream`
- Generates Report of Investigation with enhanced features

---

## ?? Troubleshooting

### "Configuration value not found"
- Check that you've set up User Secrets or Environment Variables
- Verify the key names match exactly (case-sensitive)
- Run `dotnet user-secrets list` to see configured values

### "Unauthorized" or "401" errors
- API key may be incorrect or expired
- Check that the endpoint URL is correct
- Verify the deployment name matches your Azure OpenAI deployment

### Secrets showing in git
- Run `git status` - if you see `appsettings.json`, it means .gitignore isn't working
- Make sure you're in the correct directory
- Run `git rm --cached TsaStyleGuide.EntryPoints/appsettings.json` to remove from tracking

---

## ?? Need Help?

- Check `SECURITY_ALERT.md` for security-related issues
- Review Azure documentation: https://learn.microsoft.com/azure/
- Contact your team lead or security administrator

---

**Remember: Never commit secrets to git!**
