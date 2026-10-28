# Security Assessment Report

**Generated:** 2026-10-28T23:06:48.504437Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 7 |
| CVE Vulnerabilities | 1 |
| CWE Vulnerabilities | 6 |
| Total Rules Assessed | 59 |
| Rules Passed | 53 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 3 |
| optional | 4 |
| potential | 0 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass
- **Severity:** high
- **Story Points:** 1
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient and System.Data.SqlClient SQL Data Provider Security Feature Bypass vulnerability.

Severity: HIGH

Affected dependency: Microsoft.Data.SqlClient 2.1.4 (declared at packages.config:14); affected versions are below 2.1.7.

Recommended fix: Upgrade Microsoft.Data.SqlClient to 2.1.7 or later.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-570: Expression is Always False
- **Category:** Code Quality
- **Severity:** optional
- **Story Points:** 1
- **Files:** Controllers/CoursesController.cs

CoursesController.Details and Delete compare the result of LINQ Single() with null (lines 29-34 and 210-215). Single() returns a non-null element or throws when no element matches, so each subsequent course == null condition is unreachable and always false.

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services/NotificationService.cs

NotificationService grants MessageQueueAccessRights.FullControl to the Everyone principal when creating the notification queue (line 23), allowing unintended local actors to read or modify the queue contents.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs

CoursesController.Edit binds TeachingMaterialImagePath from the posted model (line 130), stores the value when no replacement upload is supplied (line 191), and later uses the persisted value as input to Server.MapPath before deleting a file (lines 170-175). The path is not constrained to the teaching-material upload directory, allowing relative traversal to resolve beyond the intended directory.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers/CoursesController.cs

CoursesController.Edit binds TeachingMaterialImagePath from the posted model (line 130) and persists it without path validation when the upload is empty (line 191). CoursesController.DeleteConfirmed passes that persisted value to Server.MapPath and deletes the resulting file if it exists (lines 227-235), without rejecting relative traversal segments such as .. .

### CWE-434: Unrestricted Upload of File with Dangerous Type
- **Category:** File & Path Security
- **Severity:** mandatory
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs

CoursesController.Create and Edit accept uploaded content after checking only the user-supplied filename extension and file size (lines 52-67 and 135-150). The file bytes are saved directly beneath the web application upload directory (lines 76-87 and 159-180); the content is not verified to be an image, so arbitrary content can be stored under an allowed image extension.

### CWE-502: Deserialization of Untrusted Data
- **Category:** Injection Attacks
- **Severity:** mandatory
- **Story Points:** 13
- **Files:** Services/NotificationService.cs

NotificationService creates the private notification queue with FullControl granted to Everyone (lines 20-24), then ReceiveNotification converts a message body to a string and deserializes it into Notification using JsonConvert.DeserializeObject<Notification> (lines 70-76). The received queue content is not authenticated or validated before the resulting object is returned to callers.
