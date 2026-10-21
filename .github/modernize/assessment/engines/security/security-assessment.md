# Security Assessment Report

**Generated:** 2026-10-21T05:58:41.9457936Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 4 |
| CVE Vulnerabilities | 1 |
| CWE Vulnerabilities | 3 |
| Total Rules Assessed | 59 |
| Rules Passed | 56 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 1 |
| optional | 3 |
| potential | 0 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass
- **Severity:** high
- **Story Points:** 1
- **Files:** packages.config:14, ContosoUniversity.csproj:134

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient SQL Data Provider Security Feature Bypass.

Severity: HIGH.

Affected dependency: Microsoft.Data.SqlClient 2.1.4 (declared in packages.config:14; referenced by the project at ContosoUniversity.csproj:134). This version is in the vulnerable range < 2.1.7.

Recommended fix: Upgrade Microsoft.Data.SqlClient to 2.1.7 or later in the supported release line.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services/NotificationService.cs:23

NotificationService creates the MSMQ queue and grants the Everyone principal MessageQueueAccessRights.FullControl. This allows unintended actors to read and modify the notification queue.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs:130, Controllers/CoursesController.cs:172

The Edit action binds TeachingMaterialImagePath from the request and later passes that value to Server.MapPath before deleting the resulting file. A caller can supply a path containing traversal segments to target a file outside the teaching-material directory.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers/CoursesController.cs:130, Controllers/CoursesController.cs:172

The Edit action binds TeachingMaterialImagePath from the request and calls Server.MapPath on the supplied value before file deletion. Relative traversal segments are not rejected or constrained to the teaching-material directory.
