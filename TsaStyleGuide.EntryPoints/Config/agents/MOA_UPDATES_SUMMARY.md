# MOA.yaml Updates Summary

## Date: January 2025

### Overview
Updated the `moa.yaml` agent configuration file based on the official TSA MOI/MOA template and legal requirements for admissible evidence.

---

## FINAL REVISION - Simplified for Cover Sheet Purpose

### Major Simplification (Option 1)
After reviewing the official template, the `moa.yaml` has been **significantly simplified** to reflect that MOI/MOA documents are **simple cover sheets** (1-2 paragraphs), not comprehensive reports like ROI.

---

## Key Changes Made

### 1. **Removed ROI-Specific Content** ?
Eliminated content that belongs in Report of Investigation (ROI), not MOI/MOA:
- ? Case Information (Case Number, ECMS matching)
- ? Administrative Status tracking
- ? Detailed Allegations tracking
- ? Report Distribution requirements
- ? Issue Spotting (belongs in ROI)
- ? Legal Review requirements
- ? Findings and comprehensive witness tracking

### 2. **Removed All Duplicates** ?
Cleaned up duplicate entries that were present in:
- Step 3: Direct Quotations (was listed twice)
- Step 4: Warnings (was listed twice)
- Step 4: Depth Over Breadth (was listed twice)
- Step 5: Reader Perspective (was listed twice)
- Step 6: Attachments (was listed twice)

### 3. **Streamlined to 6 Focused Steps** ?
**Old Structure:** 7 steps with extensive ROI-level content (120+ lines)
**New Structure:** 6 focused steps for cover sheet creation (60 lines)

1. **Template Structure and Formatting** - MOI/MOA specific structure
2. **Subject Matter/Remarks Content** - 1-2 paragraph guidance with hearsay compliance
3. **Attachments** - Proper formatting and required attachments
4. **Language and Style** - Concise writing guidelines
5. **Required Fields Verification** - The 5 key fields from template
6. **Final Checks** - Length, hearsay, completeness

### 4. **Emphasized Cover Sheet Purpose** ?
Updated objective to clearly state:
- "MOI/MOA documents serve as cover sheets to direct evidence attachments"
- "Should be limited to 1-2 paragraphs"
- Focus on directing readers to attachments, not summarizing content

### 5. **Hearsay Rule** ?
Maintained critical legal constraint:
- Investigator writings are inadmissible hearsay
- Exception: Behavioral observations during interviews
- Added hearsay compliance checks throughout

### 6. **Template Structure Match** ?
Aligned exactly with the official template:
```
1. Header: "TSA INVESTIGATIONS MEMORANDUM OF INTERVIEW OR ACTIVITY"
2. Type of Activity (checkbox): Personal Interview, Telephone Interview, Records Review, Other
3. Required Fields: Date, Activity or Interview of, Conducted by, Location
4. Subject Matter/Remarks: 1-2 paragraphs
5. Attachments: Standardized format (A), (B), (C)...
```

### 7. **Attachment Format** ?
Maintained standardized format:
```
(A) Statement of Smith, dated May 20, 2025
(B) Rights Advisement, dated May 20, 2025
(C) Audio recording of interview, dated May 20, 2025
```

### 8. **Required Elements for MOI/MOA** ?
Clear guidance on what MUST be included:
- Date and time of interview/activity
- Location of interview/activity
- Reference to attachments
- Type of activity selection
- All 5 required fields filled

### 9. **What NOT to Include** ?
Explicit guidance on what to avoid:
- ? Detailed testimony summaries (goes in attachments)
- ? "Off the record" comments
- ? Investigator interpretations
- ? Lengthy narratives

---

## Document Comparison

| Aspect | Before | After |
|--------|--------|-------|
| **Primary Focus** | Hybrid MOI/ROI | Pure MOI/MOA cover sheet |
| **Steps** | 7 complex steps | 6 streamlined steps |
| **Content Scope** | Comprehensive report | Simple 1-2 paragraph cover sheet |
| **Duplicates** | 5+ duplicate entries | 0 duplicates |
| **Line Count** | ~120 lines | ~60 lines |
| **ROI Content** | Included (incorrect) | Removed (correct) |

---

## Template Reference
The updates are based on the official template: `Template MOI Sample.docx` located in `TsaStyleGuide.EntryPoints/Config/examples/`

---

## What MOI/MOA Should Look Like Now

### Example Structure:
```
TSA INVESTIGATIONS
MEMORANDUM OF INTERVIEW OR ACTIVITY

Type of Activity: ? Personal Interview ? Telephone Interview ? Records Review ? Other
Date: May 20, 2025
Activity or Interview of: John Smith, TSO
Conducted by: Special Agent Jane Doe
Location of Interview/Activity: TSA Headquarters, Arlington, VA

Subject Matter/Remarks:

On May 20, 2025, at 1400 hours, the investigator interviewed John Smith regarding 
allegations of misconduct. The interview was conducted at TSA Headquarters. 
Mr. Smith provided a written statement addressing the allegations. See Attachment A 
for the complete statement and Attachment B for the Rights Advisement form.

Attachment(s):
(A) Statement of Smith, dated May 20, 2025
(B) Rights Advisement (Garrity Warning), dated May 20, 2025
```

---

## Benefits of Simplified Approach

1. **Legally Compliant** - Focuses on admissible evidence in attachments
2. **Easier to Use** - Clear, concise instructions for cover sheet creation
3. **Correct Scope** - MOI/MOA no longer confused with ROI
4. **Template Match** - Aligns with official TSA template structure
5. **Faster Creation** - Less complexity = quicker document generation
6. **Cleaner Output** - No extraneous content

---

## Testing Recommendations
1. ? Test with simple interview scenario (should produce 1-2 paragraphs)
2. ? Verify all 5 required fields are populated
3. ? Confirm attachments use correct format
4. ? Check that detailed testimony stays in attachments
5. ? Validate hearsay compliance
6. ? Ensure output matches template structure

---

## Additional Files Updated

### .gitignore ?
Added `**/Config/examples/` to exclude sample documents from version control

---

## Next Steps
- ? MOI/MOA configuration is now production-ready
- Consider creating separate ROI configuration if comprehensive reports are needed
- Test with real-world interview scenarios
- Gather user feedback on output quality
