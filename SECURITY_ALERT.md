# SECURITY WARNING - Exposed Credentials Detected

## ?? IMMEDIATE ACTION REQUIRED

Your repository previously contained exposed API keys and connection strings in `appsettings.json`. These have now been secured, but **you must take immediate action**:

---

## ?? Step 1: Rotate ALL Exposed Credentials

The following credentials were exposed and MUST be rotated immediately:

### 1. Azure OpenAI API Key
- **Location:** Azure OpenAI Service
- **Action:** Go to Azure Portal ? Your OpenAI Resource ? Keys and Endpoint ? Regenerate keys
- **Exposed Key:** `<REDACTED_AZURE_OPENAI_KEY>`

### 2. Application Insights Connection String
- **Location:** Azure Application Insights
- **Action:** Consider rotating the instrumentation key
- **Exposed:** `InstrumentationKey=REDACTED`

### 3. Azure ML Connection String
- **Location:** Azure Machine Learning Service
- **Action:** Rotate credentials
- **Exposed:** Connection string with subscription ID `fa9266c1-98b5-4a5a-9f0a-1fccbe309628`

### 4. Azure AI Agent ID
- **Exposed:** `asst_ycXmlLGOJguZO4H3Bsb3i3wk`
- **Action:** If this is sensitive, consider regenerating

---

## ?? Step 2: Remove Secrets from Git History

Even though we've added `.gitignore`, the secrets are still in git history. You need to:

### Option A: Using git-filter-repo (Recommended)
```bash
# Install git-filter-repo
pip install git-filter-repo

# Remove the file from history
git filter-repo --path TsaStyleGuide.EntryPoints/appsettings.json --invert-paths

# Force push to remote (WARNING: This rewrites history)
git push origin --force --all
```

### Option B: Using BFG Repo-Cleaner
```bash
# Download BFG from https://rtyley.github.io/bfg-repo-cleaner/

# Remove the file
java -jar bfg.jar --delete-files appsettings.json

# Clean up and force push
git reflog expire --expire=now --all
git gc --prune=now --aggressive
git push origin --force --all
```

### Option C: If Repository is Public - Create New Repository
If the repository is public and contains sensitive data, the safest option is:
1. Create a new repository
2. Copy code (without .git folder)
3. Initialize new git repository
4. Push to new remote
5. Archive/delete old repository

---

## ??? Step 3: Set Up Proper Secret Management

### Use Azure Key Vault (Recommended for Production)

1. **Create Azure Key Vault:**
```bash
az keyvault create --name <your-keyvault-name> --resource-group <your-rg> --location eastus2
```

2. **Store Secrets:**
```bash
az keyvault secret set --vault-name <your-keyvault-name> --name "AzureOpenAI-ApiKey" --value "<new-api-key>"
az keyvault secret set --vault-name <your-keyvault-name> --name "ApplicationInsights-ConnectionString" --value "<connection-string>"
```

3. **Update your code to use Key Vault:**
```csharp
// In Program.cs or Startup
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

### Use User Secrets for Local Development

```bash
# Navigate to project directory
cd TsaStyleGuide.EntryPoints

# Set secrets
dotnet user-secrets init
dotnet user-secrets set "AzureOpenAISettings:ApiKey" "<your-api-key>"
dotnet user-secrets set "AzureMonitor:ConnectionString" "<your-connection-string>"
```

### Use Environment Variables

Create a `.env` file (already gitignored):
```env
AZURE_OPENAI_ENDPOINT=https://your-openai-endpoint.openai.azure.com/
AZURE_OPENAI_API_KEY=your-new-api-key-here
APPLICATION_INSIGHTS_CONNECTION_STRING=your-connection-string-here
```

Update `appsettings.json` to reference environment variables:
```json
{
  "AzureOpenAISettings": {
    "Endpoint": "",
    "ApiKey": ""
  }
}
```

Load in `Program.cs`:
```csharp
builder.Configuration["AzureOpenAISettings:ApiKey"] = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");
```

---

## ?? Step 4: Set Up Configuration Template

1. **Copy the template:**
```bash
cp TsaStyleGuide.EntryPoints/appsettings.json.example TsaStyleGuide.EntryPoints/appsettings.json
```

2. **Fill in your NEW credentials** (after rotating)

3. **Verify .gitignore is working:**
```bash
git status
# appsettings.json should NOT appear in untracked files
```

---

## ? Security Checklist

- [ ] Rotated Azure OpenAI API Key
- [ ] Rotated Application Insights connection string
- [ ] Rotated Azure ML connection strings
- [ ] Removed secrets from git history
- [ ] Set up Azure Key Vault or User Secrets
- [ ] Verified `.gitignore` is excluding `appsettings.json`
- [ ] Updated local `appsettings.json` with new credentials
- [ ] Tested application with new credentials
- [ ] Documented secret management process for team
- [ ] Set up secret scanning (GitHub Advanced Security or similar)

---

## ?? Ongoing Security Practices

### Enable GitHub Secret Scanning (if using GitHub)
1. Go to repository Settings ? Security & analysis
2. Enable "Secret scanning"
3. Enable "Push protection"

### Set Up Pre-Commit Hooks
```bash
# Install git-secrets
brew install git-secrets  # macOS
# or appropriate installation for your OS

# Set up hooks
git secrets --install
git secrets --register-aws
git secrets --add 'YOUR-CUSTOM-PATTERN'
```

### Regular Security Audits
- Review `.gitignore` regularly
- Audit dependencies for vulnerabilities
- Rotate keys on a schedule
- Monitor for unauthorized access

---

## ?? Questions?

If you need help with any of these steps, consult your security team or Azure administrator.

**Remember: Security is everyone's responsibility!**

---

**Last Updated:** January 2025
**Status:** ?? CRITICAL - Action Required
