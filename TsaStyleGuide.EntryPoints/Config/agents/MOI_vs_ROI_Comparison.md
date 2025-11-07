# MOI/MOA vs ROI - Scope Clarification

## Document Type Comparison

### MOI/MOA (Memorandum of Interview/Activity)
**Purpose:** Cover sheet to direct evidence attachments

**Length:** 1-2 paragraphs maximum

**Content:**
- Type of Activity (checkbox)
- Date
- Activity or Interview of
- Conducted by
- Location of Interview/Activity
- Brief Subject Matter/Remarks (1-2 paragraphs)
- Attachments list

**What it IS:**
- ? A cover sheet
- ? A reference document pointing to attachments
- ? Brief context for the interview/activity
- ? Documentation of behavioral observations (if applicable)

**What it is NOT:**
- ? A comprehensive report
- ? A summary of testimony
- ? An allegation tracker
- ? A findings document

---

### ROI (Report of Investigation)
**Purpose:** Comprehensive investigative report

**Length:** Multiple pages with detailed sections

**Content:**
- Case Number and ECMS tracking
- Subject identifiers and administrative status
- Detailed allegations with citations
- Findings and analysis
- Witness summaries
- Evidence analysis
- Policy citations
- Distribution requirements
- Legal review documentation
- Issue spotting and recommendations

**What it IS:**
- ? A comprehensive report
- ? Detailed analysis of allegations
- ? Findings and conclusions
- ? Complete case documentation

**What it is NOT:**
- ? A simple cover sheet
- ? Limited to 1-2 paragraphs

---

## File Configuration

| Configuration File | Purpose | Document Type |
|-------------------|---------|---------------|
| `moa.yaml` | Generate MOI/MOA cover sheets | MOI/MOA |
| `roi.yaml` | Generate comprehensive reports | ROI |

---

## When to Use Each

### Use MOI/MOA when:
- Documenting an interview
- Recording an activity (records review, site visit, etc.)
- Creating a cover sheet for attachments
- Need quick documentation of who, what, when, where

### Use ROI when:
- Writing a comprehensive investigation report
- Documenting findings and conclusions
- Analyzing multiple allegations
- Providing complete case documentation
- Closing an investigation

---

## Example MOI/MOA Output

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
the alleged policy violation on May 15, 2025. The interview was conducted at TSA 
Headquarters in Arlington, VA. Mr. Smith provided a written statement and was 
advised of his rights under Garrity. See attachments for complete documentation.

Attachment(s):
(A) Statement of Smith, dated May 20, 2025
(B) Rights Advisement (Garrity Warning), dated May 20, 2025
(C) Audio recording of interview, dated May 20, 2025
```

**Note:** The actual testimony, details, and evidence are in the attachments, 
NOT in the MOI body. The MOI simply provides context and points to the evidence.

---

## Key Differences Summary

| Feature | MOI/MOA | ROI |
|---------|---------|-----|
| Length | 1-2 paragraphs | Multiple pages |
| Purpose | Cover sheet | Comprehensive report |
| Testimony | In attachments | Analyzed in body |
| Allegations | Referenced briefly | Detailed analysis |
| Findings | Not included | Detailed findings |
| Case Info | Minimal | Comprehensive |
| Distribution | Not required | Required |
| Legal Review | Not required | Required for PR cases |

---

## Agent Behavior

### `moa.yaml` Agent WILL:
- Create 1-2 paragraph cover sheets
- Focus on the 5 required fields
- Direct readers to attachments
- Avoid detailed testimony summaries
- Maintain hearsay compliance

### `moa.yaml` Agent WILL NOT:
- Create multi-page reports
- Summarize testimony in detail
- Track allegations comprehensively
- Include findings or conclusions
- Generate distribution lists
- Perform issue spotting analysis

---

## Migration Note

The previous `moa.yaml` configuration was incorrectly mixing MOI/MOA and ROI 
requirements. This has been corrected. If comprehensive reports are needed, 
use or create an ROI-specific configuration file.
