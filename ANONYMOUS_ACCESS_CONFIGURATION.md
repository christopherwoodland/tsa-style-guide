# Anonymous Access Configuration

## ? All Endpoints Configured for Anonymous Access

All TSA Style Guide API endpoints have been explicitly configured to allow **anonymous access** (no authentication required).

---

## **Endpoints with Anonymous Access:**

### 1. **MOA/MOI Endpoint**
- **Route:** `POST /api/agent/sk/moa/stream`
- **Controller:** `TsaStyleGuideSemanticKernelController`
- **Authentication:** `[AllowAnonymous]` ?
- **Purpose:** Generate Memorandum of Interview/Activity (cover sheets)

### 2. **ROI Endpoint**
- **Route:** `POST /api/agent/sk/roi/stream`
- **Controller:** `TsaStyleGuideRoiSemanticKernelController`
- **Authentication:** `[AllowAnonymous]` ?
- **Purpose:** Generate Report of Investigation

### 3. **ROI2 Endpoint**
- **Route:** `POST /api/agent/sk/roi2/stream`
- **Controller:** `TsaStyleGuideRoi2SemanticKernelController`
- **Authentication:** `[AllowAnonymous]` ?
- **Purpose:** Generate enhanced Report of Investigation with MOI label support

---

## **Configuration Details:**

### **Controller-Level Anonymous Access**

Each controller class is decorated with `[AllowAnonymous]` at the class level:

```csharp
[ApiController]
[Route("api/agent/sk/roi2")]
[AllowAnonymous]  // Allows anonymous access to all endpoints in this controller
public class TsaStyleGuideRoi2SemanticKernelController : ControllerBase
{
    // ...
}
```

### **Method-Level Anonymous Access**

Each endpoint method is also decorated with `[AllowAnonymous]`:

```csharp
[HttpPost("stream", Name = "StreamAgentConversationRoi2")]
[AllowAnonymous]  // Explicitly allow anonymous access to this endpoint
public async Task StreamResponse(CancellationToken cancellationToken)
{
    // ...
}
```

---

## **Authentication/Authorization Status:**

### **Global Authentication:** ? Disabled

In `TsaAgentStartup.cs`, the authentication middleware is commented out:

```csharp
public void DoWebStartup(IApplicationBuilder app)
{
    // Temporarily disable authentication for development/testing
    // app.UseAuthentication();
    // app.UseAuthorization();
}
```

### **Endpoint-Level Authorization:** ? Explicitly Allowed

All endpoints have `[AllowAnonymous]` attributes, which means:
- No authentication tokens required
- No authorization checks performed
- Endpoints are publicly accessible

---

## **Testing Anonymous Access:**

### **Using cURL:**

```sh
# No authentication headers required
curl -X POST https://localhost:7000/api/agent/sk/roi2/stream \
  -H "Content-Type: text/plain" \
  -H "Text-Return-Type: HTML" \
  -d "Test message"
```

### **Using JavaScript:**

```javascript
// No authentication headers required
const response = await fetch('/api/agent/sk/roi2/stream', {
  method: 'POST',
  headers: {
    'Content-Type': 'text/plain',
    'Text-Return-Type': 'HTML'
  },
  body: 'Test message'
});
```

### **Using Postman:**

1. Set request type: `POST`
2. URL: `https://localhost:7000/api/agent/sk/roi2/stream`
3. **No Authorization tab needed** - leave it as "No Auth"
4. Headers: Add `Content-Type: text/plain`
5. Body: Add your message
6. Click Send

---

## **Security Considerations:**

### **?? Production Recommendations:**

If deploying to production, consider:

1. **Enable Authentication:**
   - Uncomment authentication in `TsaAgentStartup.cs`
   - Use Azure AD, JWT tokens, or API keys
   - Remove `[AllowAnonymous]` from sensitive endpoints

2. **Rate Limiting:**
   - Already configured (30 requests per minute per IP)
   - Adjust limits in `Program.cs` if needed

3. **API Key Protection:**
   - Use Azure Key Vault for production secrets
   - Never commit API keys to git
   - Rotate keys regularly

4. **Network Security:**
   - Use Azure Private Link
   - Configure NSG rules
   - Enable HTTPS only

5. **Logging and Monitoring:**
   - Application Insights enabled
   - Log all API access
   - Set up alerts for suspicious activity

---

## **Enabling Authentication (Future):**

If you need to enable authentication later:

### **Step 1: Uncomment Authentication Middleware**

In `TsaAgentStartup.cs`:
```csharp
public void DoWebStartup(IApplicationBuilder app)
{
    app.UseAuthentication();     // Enable authentication
    app.UseAuthorization();      // Enable authorization
}
```

### **Step 2: Remove [AllowAnonymous] Attributes**

Remove or comment out `[AllowAnonymous]` from controllers:

```csharp
[ApiController]
[Route("api/agent/sk/roi2")]
// [AllowAnonymous]  // Commented out - now requires auth
public class TsaStyleGuideRoi2SemanticKernelController : ControllerBase
```

### **Step 3: Configure Authentication Scheme**

Add in `Program.cs` or `Startup.cs`:

```csharp
// JWT Authentication example
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://your-authority.com";
        options.Audience = "your-audience";
    });

// OR Azure AD Authentication
builder.Services.AddAuthentication(AzureADDefaults.BearerAuthenticationScheme)
    .AddAzureADBearer(options => Configuration.Bind("AzureAd", options));
```

### **Step 4: Add Authorization Policies (Optional)**

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ROIAccess", policy =>
        policy.RequireClaim("role", "Investigator"));
});

// Then use in controller:
[Authorize(Policy = "ROIAccess")]
public class TsaStyleGuideRoi2SemanticKernelController : ControllerBase
```

---

## **Current Configuration Summary:**

| Setting | Status | Location |
|---------|--------|----------|
| Global Authentication | ? Disabled | `TsaAgentStartup.cs` |
| Global Authorization | ? Disabled | `TsaAgentStartup.cs` |
| MOA Endpoint | ? Anonymous | `TsaStyleGuideSemanticKernelController.cs` |
| ROI Endpoint | ? Anonymous | `TsaStyleGuideRoiSemanticKernelController.cs` |
| ROI2 Endpoint | ? Anonymous | `TsaStyleGuideRoi2SemanticKernelController.cs` |
| Rate Limiting | ? Enabled | `Program.cs` (30 req/min/IP) |
| HTTPS | ? Enforced | `Program.cs` |

---

## **Build Status:**

? **Build: Successful**  
? **All Controllers: Updated with [AllowAnonymous]**  
? **Authentication: Explicitly Disabled**  
? **Ready for Anonymous Access**

---

**Status:** ? All endpoints are configured for anonymous access  
**Last Updated:** January 2025  
**Environment:** Development/Testing
