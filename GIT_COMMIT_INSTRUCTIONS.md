# Git Commit Instructions

## ?? BEFORE YOU COMMIT - READ THIS

### Step 1: Verify No Secrets Are Being Committed

Run this command to check:
```bash
git status
```

**YOU SHOULD SEE:**
```
Modified:
  .gitignore

Untracked files:
  DEVELOPER_SETUP.md
  SECURITY_ALERT.md
  SECURITY_SUMMARY.md
  TsaStyleGuide.EntryPoints/appsettings.json.example
```

**YOU SHOULD NOT SEE:**
```
TsaStyleGuide.EntryPoints/appsettings.json  ? (If you see this, STOP!)
```

If you see `appsettings.json` (without `.example`), **DO NOT COMMIT**. It means secrets might be included.

---

### Step 2: Remove appsettings.json from Git Tracking (If Previously Committed)

If `appsettings.json` was previously committed, remove it from tracking:

```bash
git rm --cached TsaStyleGuide.EntryPoints/appsettings.json
```

This removes it from git tracking but keeps the file locally.

---

### Step 3: Stage Security Improvements

```bash
# Stage the security-related changes
git add .gitignore
git add DEVELOPER_SETUP.md
git add SECURITY_ALERT.md
git add SECURITY_SUMMARY.md
git add TsaStyleGuide.EntryPoints/appsettings.json.example
```

---

### Step 4: Commit with Appropriate Message

```bash
git commit -m "?? Security: Implement secret management and exclude appsettings.json

- Enhanced .gitignore to exclude appsettings.json and other secret files
- Created appsettings.json.example template for safe configuration
- Added SECURITY_ALERT.md with credential rotation instructions
- Added DEVELOPER_SETUP.md for secure local development setup
- Added SECURITY_SUMMARY.md documenting security improvements

BREAKING CHANGE: appsettings.json is now gitignored. 
Developers must use User Secrets or copy appsettings.json.example.

See SECURITY_ALERT.md for CRITICAL ACTIONS REQUIRED."
```

---

### Step 5: CRITICAL - Clean Git History

?? **The secrets are still in git history!** You must clean them:

#### Option A: Using git-filter-repo (Recommended)

```bash
# Install git-filter-repo
pip install git-filter-repo

# Backup your repository first!
cd ..
cp -r TsaStyleGuide.EntryPoints TsaStyleGuide.EntryPoints.backup

# Go back to repo
cd TsaStyleGuide.EntryPoints

# Remove the file from ALL history
git filter-repo --path TsaStyleGuide.EntryPoints/appsettings.json --invert-paths

# Force push (THIS REWRITES HISTORY - coordinate with team!)
git push origin --force --all
git push origin --force --tags
```

#### Option B: Using BFG Repo-Cleaner

```bash
# Download BFG from https://rtyley.github.io/bfg-repo-cleaner/

# Backup first!
cd ..
cp -r TsaStyleGuide.EntryPoints TsaStyleGuide.EntryPoints.backup
cd TsaStyleGuide.EntryPoints

# Remove the file
java -jar bfg.jar --delete-files appsettings.json

# Clean up
git reflog expire --expire=now --all
git gc --prune=now --aggressive

# Force push
git push origin --force --all
```

#### Option C: Create New Repository (Safest for Public Repos)

If the repository is public:

```bash
# 1. Create new empty repository on GitHub/Azure DevOps
# 2. Copy code WITHOUT .git folder
cd ..
mkdir TsaStyleGuide.Clean
cp -r TsaStyleGuide.EntryPoints/* TsaStyleGuide.Clean/
# Don't copy .git folder!

# 3. Initialize new repo
cd TsaStyleGuide.Clean
git init
git add .
git commit -m "Initial commit with security fixes"

# 4. Push to new remote
git remote add origin <new-repo-url>
git push -u origin master

# 5. Archive/delete old repository
# 6. Update team about new repository location
```

---

### Step 6: Verify History is Clean

```bash
# Search git history for the exposed API key
git log --all --source --full-history -S "<REDACTED_AZURE_OPENAI_KEY>"

# Should return empty if cleaned successfully
```

---

### Step 7: Rotate ALL Credentials

Even after cleaning git history, you MUST rotate:

1. **Azure OpenAI API Key** ??
   - Go to Azure Portal ? OpenAI Resource ? Keys ? Regenerate

2. **Application Insights Connection String** ??
   - Consider rotating the instrumentation key

3. **Azure ML Credentials** ??
   - Rotate any exposed connection strings

4. **Test with new credentials**
   - Update your local User Secrets
   - Test the application

---

### Step 8: Set Up Your Local Secrets

```bash
cd TsaStyleGuide.EntryPoints

# Initialize user secrets
dotnet user-secrets init

# Set NEW credentials (after rotation!)
dotnet user-secrets set "AzureOpenAISettings:Endpoint" "https://your-endpoint.openai.azure.com/"
dotnet user-secrets set "AzureOpenAISettings:ApiKey" "<NEW-KEY-AFTER-ROTATION>"
dotnet user-secrets set "AzureMonitor:ConnectionString" "<NEW-CONNECTION-STRING>"
dotnet user-secrets set "AgentConfig:Id" "your-agent-id"

# Verify
dotnet user-secrets list
```

---

### Step 9: Notify Your Team

Send this message to your team:

```
?? SECURITY UPDATE - Action Required

We've implemented security improvements to protect API keys and secrets.

IMMEDIATE ACTIONS NEEDED:
1. Pull the latest changes: git pull
2. Copy appsettings.json.example to appsettings.json
3. Set up User Secrets (see DEVELOPER_SETUP.md)
4. Never commit appsettings.json to git

IMPORTANT: All production credentials have been rotated.
Contact [admin] if you need access to production keys.

See DEVELOPER_SETUP.md for full instructions.
```

---

## ? Final Checklist

Before you push:

- [ ] Verified `appsettings.json` is NOT in `git status`
- [ ] Committed security-related files only
- [ ] Cleaned git history (if applicable)
- [ ] Rotated ALL exposed credentials
- [ ] Set up local User Secrets with NEW credentials
- [ ] Tested application with new credentials
- [ ] Notified team about changes
- [ ] Updated production Key Vault (if applicable)

---

## ?? DO NOT:

- ? Push before cleaning git history
- ? Push before rotating credentials
- ? Share the old credentials with anyone
- ? Reuse the exposed credentials anywhere

---

## ? DO:

- ? Follow the steps in order
- ? Rotate credentials immediately
- ? Clean git history before sharing
- ? Use User Secrets or Key Vault going forward
- ? Review all changes before pushing

---

**If you have any questions or concerns, contact your security team before proceeding.**

**Remember: Security is everyone's responsibility!**
