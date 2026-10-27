# Security Assessment Report

**Generated:** 2026-10-27T03:50:03.7468516Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 5 |
| CVE Vulnerabilities | 1 |
| CWE Vulnerabilities | 4 |
| Total Rules Assessed | 59 |
| Rules Passed | 55 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 1 |
| optional | 4 |
| potential | 0 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass 
- **Severity:** high
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass 

Severity: HIGH

Affected dependencies:
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14); affected range < 2.1.7; patched version 
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14); affected range >= 3.0.0, < 3.1.5; patched version 
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14); affected range >= 4.0.0, < 4.0.5; patched version 
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14); affected range >= 5.0.0, < 5.1.3; patched version 

Recommended fix: upgrade affected dependencies to a patched version listed above.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-570: Expression is Always False
- **Category:** Code Quality
- **Severity:** optional
- **Story Points:** 1
- **Files:** Controllers/CoursesController.cs:29-32

CoursesController.Details calls Single(), which either returns a non-null entity or throws when no result exists; the subsequent course == null condition at line 30 is unreachable and can never be true.

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services/NotificationService.cs:23

NotificationService creates the private MSMQ queue and assigns MessageQueueAccessRights.FullControl to Everyone (line 23). This allows any local actor with queue access to read, send, or modify messages beyond the application service principal.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs:130, Controllers/CoursesController.cs:172

CoursesController.Edit accepts TeachingMaterialImagePath through model binding. When an uploaded image is supplied, the action passes that caller-controlled value to Server.MapPath and deletes the resolved file without checking that the canonical path remains beneath the TeachingMaterials upload directory (lines 130, 170-175). A crafted relative path can therefore target a file outside the intended upload directory.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers/CoursesController.cs:130, Controllers/CoursesController.cs:172

The model-bound TeachingMaterialImagePath is passed to Server.MapPath during CoursesController.Edit, then the resulting path is deleted (lines 130, 170-175). Relative traversal segments such as ../ are not rejected or constrained to the upload directory.

