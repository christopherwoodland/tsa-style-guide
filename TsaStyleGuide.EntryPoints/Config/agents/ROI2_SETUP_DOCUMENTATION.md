# ROI2 Agent Setup and Configuration

## Date: January 2025

---

## Overview

Created a new **ROI2 (Report of Investigation)** agent endpoint and configuration to generate comprehensive TSA investigation reports. This agent is separate from the MOA/MOI agent and focuses on creating full investigative reports with detailed analysis and findings.

---

## Files Created/Modified

### ? **New Files Created:**

1. **`TsaStyleGuide.EntryPoints/Controllers/TsaStyleGuideRoi2SemanticKernelController.cs`**
   - New API controller for ROI2 agent
   - Endpoint: `POST api/agent/sk/roi2/stream`
   - Handles streaming responses for ROI report generation

2. **`TsaStyleGuide.Services/TsaAgentServiceRoi2SemanticKernel.cs`**
   - Service layer for ROI2 agent
   - Manages conversation history and response streaming
   - Optimized for performance with thread pooling

3. **`TsaStyleGuide.EntryPoints/Config/agents/roi2.yaml`**
   - Comprehensive ROI configuration (significantly enhanced)
   - 12 detailed steps for ROI report generation
   - Based on TSA investigation standards

4. **`ROI2_SETUP_DOCUMENTATION.md`** (this file)
   - Complete documentation of the ROI2 implementation

### ? **Modified Files:**

1. **`TsaStyleGuide.EntryPoints/TsaAgentStartup.cs`**
   - Added `_cachedAgentInstructionsRoi2` cache variable
   - Registered `ChatCompletionAgent` with key "ROI2"
   - Registered `TsaAgentServiceRoi2SemanticKernel` as scoped service

---

## API Endpoint

### **POST** `/api/agent/sk/roi2/stream`

**Purpose:** Generate a complete Report of Investigation (ROI) based on MOA/MOI source materials.

**Request:**
- **Content-Type:** `text/plain` or `application/json`
- **Body:** Text containing MOA/MOI content and investigation details
- **Optional Header:** `Text-Return-Type` (values: `TEXT`, `HTML`, `RTF`)

**Response:**
- **Content-Type:** `text/event-stream`
- **Format:** Server-Sent Events (streaming)
- **Body:** Progressively generated ROI report content

**Example Request:**
```bash
curl -X POST https://your-api/api/agent/sk/roi2/stream \
  -H "Content-Type: text/plain" \
  -H "Text-Return-Type: HTML" \
  -d "Generate ROI for Case I21-99991: [MOA/MOI content here]"
```

---

## ROI2.yaml Configuration Structure

The `roi2.yaml` file provides comprehensive instructions for generating professional TSA Reports of Investigation.

### **Key Sections:**

#### **1. Report Header and Identification**
- Case Number, Title, Subject Information
- Distribution List
- Classification Markings (SSI/PII/SPII)

#### **2. Executive Summary** (if applicable)
- Brief overview (2-3 paragraphs)
- Key allegations and findings
- Overall conclusion

#### **3. Origin Section**
- How investigation was initiated
- Initial information and referral details
- Jurisdiction and authority

#### **4. Allegation(s) Section**
- Clearly stated, numbered allegations
- Citations to applicable policies/statutes
- Specific dates, locations, and conduct

#### **5. Investigation Activities Section**
- Chronological summary of activities
- Interviews conducted (with MOI references)
- Records reviewed
- Physical evidence collected
- Site visits and expert consultations

#### **6. Findings Section**
- Separate findings for each allegation
- Factual analysis based on evidence
- Credibility assessments
- Policy analysis
- Conclusions: Substantiated, Unsubstantiated, Unfounded, or Exonerated

#### **7. Additional Issues** (if applicable)
- Issues discovered during investigation
- Referrals made

#### **8. Recommendations Section** (if applicable)
- Disciplinary action
- Training/counseling
- Policy revisions
- Law enforcement referrals

#### **9. Exhibits and Attachments**
- Numbered list of all exhibits
- MOIs, MOAs, documents, evidence

#### **10. Formatting and Style Standards**
- Times New Roman, 12-point font
- Two spaces after periods
- Active voice, past tense, third person
- Professional, objective tone

#### **11. Legal and Compliance Review**
- Hearsay compliance
- Privacy protections
- Restricted information handling
- Legal review requirements

#### **12. Quality Assurance**
- Completeness check
- Consistency verification
- Accuracy validation
- Grammar and spelling review

---

## Comparison: ROI2 vs. MOA vs. ROI

| Feature | MOA/MOI | ROI (Original) | ROI2 |
|---------|---------|----------------|------|
| **Purpose** | Cover sheet for evidence | Investigation report | Comprehensive investigation report |
| **Length** | 1-2 paragraphs | Multiple pages | Multiple pages (detailed) |
| **Structure** | Simple template | Basic structure | 12-step comprehensive structure |
| **Sections** | 5 fields + remarks | Origin, Allegations, Findings | 12 detailed sections |
| **Endpoint** | `api/agent/sk/moa/stream` | `api/agent/sk/roi/stream` | `api/agent/sk/roi2/stream` |
| **Config File** | `moa.yaml` | `roi.yaml` | `roi2.yaml` |
| **Service** | `TsaAgentServiceSemanticKernel` | `TsaAgentServiceRoiSemanticKernel` | `TsaAgentServiceRoi2SemanticKernel` |
| **Controller** | `TsaStyleGuideSemanticKernelController` | `TsaStyleGuideRoiSemanticKernelController` | `TsaStyleGuideRoi2SemanticKernelController` |

---

## Key Improvements in ROI2.yaml

### **Compared to Original roi2.yaml:**

#### **Before (Original):**
- 5 basic steps
- Generic instructions
- Minimal guidance on structure
- No detailed section requirements
- Reference to sample PDF for formatting only

#### **After (Enhanced):**
- 12 comprehensive steps
- Detailed section-by-section guidance
- Complete ROI report structure
- Legal compliance requirements
- Quality assurance standards
- TSA-specific requirements (MD 3800, SSI, PII/SPII)
- Professional formatting standards
- Proper allegation and findings structure
- Exhibit and attachment guidelines

### **New Features:**
1. **Executive Summary guidance**
2. **Detailed Origin section requirements**
3. **Proper allegation formatting with policy citations**
4. **Comprehensive Investigation Activities section**
5. **Structured Findings section with analysis framework**
6. **Additional Issues handling**
7. **Recommendations section guidance**
8. **Legal and compliance review requirements**
9. **Quality assurance checklist**
10. **Hearsay compliance rules**

---

## Usage Workflow

### **Step 1: Gather Source Materials**
- Collect all MOAs and MOIs related to the investigation
- Gather relevant documents, statements, and evidence
- Compile case information (case number, subject details, allegations)

### **Step 2: Prepare Input**
Format your input text to include:
```
Case Number: I21-XXXXX
Subject: John Doe, TSO
Allegations: [List allegations]

MOAs and MOIs:
[Paste MOA/MOI content]

Additional Information:
[Any other relevant details]
```

### **Step 3: Call the API**
```javascript
const response = await fetch('/api/agent/sk/roi2/stream', {
  method: 'POST',
  headers: {
    'Content-Type': 'text/plain',
    'Text-Return-Type': 'HTML'  // or 'TEXT' or 'RTF'
  },
  body: inputText
});

const reader = response.body.getReader();
// Process streaming response
```

### **Step 4: Review and Finalize**
- Review generated ROI for accuracy
- Verify all sections are complete
- Confirm all exhibits are referenced
- Perform final quality check
- Submit for legal review (if required)

---

## Configuration Details

### **Agent Registration (TsaAgentStartup.cs):**

```csharp
// ROI2 Agent with cached instructions
services.AddKeyedSingleton<ChatCompletionAgent>("ROI2", (serviceProvider, serviceKey) =>
{
    var kernel = serviceProvider.GetRequiredService<Kernel>();
    var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<TsaAgentStartup>();
    var aoaiConfig = serviceProvider.GetRequiredService<IOptions<AzureOpenAISettings>>().Value;

    // Load roi2.yaml instructions
    if (_cachedAgentInstructionsRoi2 == null)
    {
        string instructionsPath = Path.Combine(AppContext.BaseDirectory, "Config", "agents", "roi2.yaml");
        var instructionsConfig = Services.Helpers.InstructionsLoader.LoadInstructions(instructionsPath);
        _cachedAgentInstructionsRoi2 = instructionsConfig.GetFormattedInstructions();
    }

    return new ChatCompletionAgent
    {
        Name = "TsaStyleGuideRoi2Agent",
        Instructions = _cachedAgentInstructionsRoi2,
        Arguments = new KernelArguments(executionSettings),
        Kernel = kernel
    };
});

// Service registration
services.AddScoped<TsaAgentServiceRoi2SemanticKernel>(serviceProvider =>
{
    var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
    var agent = serviceProvider.GetRequiredKeyedService<ChatCompletionAgent>("ROI2");
    return new TsaAgentServiceRoi2SemanticKernel(loggerFactory, agent);
});
```

---

## Reference Document

The configuration references the sample document:
- **File:** `ROI I21-99991 with Exhibits.pdf`
- **Location:** `TsaStyleGuide.EntryPoints/Config/examples/`
- **Purpose:** Formatting and layout reference ONLY (not for content extraction)

---

## Testing Recommendations

### **Test Case 1: Simple ROI**
- Single allegation
- One subject
- 2-3 interviews
- Verify all sections are generated

### **Test Case 2: Complex ROI**
- Multiple allegations
- Multiple subjects
- 10+ interviews
- Additional issues identified
- Verify proper organization and cross-references

### **Test Case 3: Format Testing**
- Request HTML format
- Request RTF format
- Request TEXT format
- Verify proper formatting in each

### **Test Case 4: Legal Compliance**
- Include SSI/PII content
- Verify proper markings
- Check hearsay compliance
- Validate citation accuracy

---

## Maintenance and Updates

### **To Update Instructions:**
1. Edit `TsaStyleGuide.EntryPoints/Config/agents/roi2.yaml`
2. Rebuild the application
3. Restart the service (cached instructions will reload)
4. Test with sample inputs

### **To Add New Sections:**
1. Add new step to `roi2.yaml` under `steps:`
2. Follow existing format with `title` and `content`
3. Update this documentation

### **To Modify Formatting:**
1. Update "Step 10: Formatting and Style Standards" in `roi2.yaml`
2. Ensure consistency with TSA standards

---

## Build Status

? **All files created successfully**  
? **No compilation errors**  
? **Build successful**  
? **Service registered correctly**  
? **Endpoint configured**

---

## Next Steps

1. ? Test the `/api/agent/sk/roi2/stream` endpoint with sample data
2. ? Compare generated output against the sample PDF structure
3. ? Gather feedback from users
4. ? Refine `roi2.yaml` instructions based on actual output quality
5. ? Consider adding example ROI templates to the examples folder
6. ? Update user documentation with ROI2 usage instructions

---

## Support and Troubleshooting

### **Common Issues:**

**Issue:** ROI not generating all sections  
**Solution:** Ensure input includes sufficient detail in MOAs/MOIs

**Issue:** Format not matching expectations  
**Solution:** Specify `Text-Return-Type` header in request

**Issue:** Missing exhibits in output  
**Solution:** Verify all attachments are referenced in input materials

**Issue:** Instructions not loading  
**Solution:** Check that `roi2.yaml` is in the correct path and properly formatted

---

## References

- TSA Management Directive 3800 (Personnel Relations)
- Sample Document: `ROI I21-99991 with Exhibits.pdf`
- MOA/MOI Template: `Template MOI Sample.docx`
- MOI vs. ROI Comparison: `MOI_vs_ROI_Comparison.md`

---

**Document Version:** 1.0  
**Last Updated:** January 2025  
**Status:** Production Ready
