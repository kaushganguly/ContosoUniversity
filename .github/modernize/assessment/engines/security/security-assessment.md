# Security Assessment Report

**Generated:** 2026-10-26T06:57:35.7699274Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 8 |
| CVE Vulnerabilities | 1 |
| CWE Vulnerabilities | 7 |
| Total Rules Assessed | 59 |
| Rules Passed | 52 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 3 |
| optional | 3 |
| potential | 2 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient and System.Data.SqlClient SQL Data Provider Security Feature Bypass Vulnerability

Severity: HIGH

Affected dependency:
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14; vulnerable version range: < 2.1.7)

Recommended fix:
  - Upgrade Microsoft.Data.SqlClient to 2.1.7 or later.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-682: Incorrect Calculation
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 5
- **Files:** PaginatedList.cs:24-28, Controllers/StudentsController.cs:15

StudentsController.Index binds the page number from request input and passes it to PaginatedList.Create. The expression (pageIndex - 1) * pageSize uses unchecked Int32 arithmetic; a sufficiently large page value overflows and produces an unintended negative Skip offset used in the database query.

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services/NotificationService.cs:20-23

NotificationService creates the private notification queue and grants MessageQueueAccessRights.FullControl to the broad Everyone principal. This allows unintended local actors to read from or write to the queue.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** 
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs:47, Controllers/CoursesController.cs:229

CoursesController.Create binds TeachingMaterialImagePath from the form when no replacement upload is provided. CoursesController.DeleteConfirmed later passes this stored value to Server.MapPath and deletes the resolved file, without checking that the result remains within the teaching-material directory. A crafted relative virtual path can therefore target a file outside the intended upload directory.

### CWE-23: Relative Path Traversal
- **Category:** 
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers/CoursesController.cs:47, Controllers/CoursesController.cs:229

The form-bound Course.TeachingMaterialImagePath is later resolved by Server.MapPath in DeleteConfirmed and passed to File.Delete. Relative parent-directory segments are not rejected or canonicalized against the teaching-material directory before deletion.

### CWE-434: Unrestricted Upload of File with Dangerous Type
- **Category:** 
- **Severity:** mandatory
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs:47, Controllers/CoursesController.cs:55, Controllers/CoursesController.cs:87

CoursesController.Create accepts an uploaded teaching-material image after checking only the client-provided filename extension and size. It does not inspect the uploaded bytes or verify the media type before saving the content under the web-served Uploads/TeachingMaterials directory, so non-image or active content can be stored using an allowed image extension.

### CWE-99: Improper Control of Resource Identifiers ('Resource Injection')
- **Category:** Injection Attacks
- **Severity:** potential
- **Story Points:** 3
- **Files:** Controllers/CoursesController.cs:47, Controllers/CoursesController.cs:229

CoursesController.Create binds TeachingMaterialImagePath from request data. CoursesController.DeleteConfirmed uses the stored value with Server.MapPath and File.Delete, allowing a user-influenced identifier to select files beyond the intended teaching-material resource.

### CWE-502: Deserialization of Untrusted Data
- **Category:** Injection Attacks
- **Severity:** mandatory
- **Story Points:** 13
- **Files:** Services/NotificationService.cs:23, Services/NotificationService.cs:74-76

NotificationService creates the MSMQ queue with Everyone full control and deserializes each received message body into Notification using JsonConvert.DeserializeObject without validating the resulting object. Queue messages therefore cross a writable boundary and are trusted as application data.

