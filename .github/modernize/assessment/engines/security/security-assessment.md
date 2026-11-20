# Security Assessment Report

**Generated:** 2026-11-20T06:01:10.5789461Z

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
| mandatory | 2 |
| optional | 3 |
| potential | 0 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass
- **Severity:** high
- **Story Points:** 1
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass

Severity: HIGH

Affected dependency:
- Microsoft.Data.SqlClient 2.1.4 (packages.config:14; vulnerable range < 2.1.7; first patched version 2.1.7)

Recommended fix: Upgrade Microsoft.Data.SqlClient to 2.1.7 or later.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services/NotificationService.cs

NotificationService creates the private notification queue and grants the Everyone principal MessageQueueAccessRights.FullControl (line 23). This allows unintended local actors to read, send, and administer notification messages.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs

CoursesController.Edit accepts TeachingMaterialImagePath in the bound POST model (line 130). When an image is uploaded, the old path is passed to Server.MapPath and then System.IO.File.Delete without validating that the resolved path remains under the teaching-material upload directory (lines 171-175). A crafted relative path can make the update delete a file outside the intended upload directory.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers/CoursesController.cs

CoursesController.Edit accepts the posted TeachingMaterialImagePath value (line 130), maps it with Server.MapPath, and deletes the resulting path (lines 171-175) without validating or canonicalizing it against the uploads directory. Relative traversal segments can therefore target files outside that directory.

### CWE-502: Deserialization of Untrusted Data
- **Category:** Injection Attacks
- **Severity:** mandatory
- **Story Points:** 13
- **Files:** Services/NotificationService.cs

NotificationService configures the MSMQ queue with Everyone FullControl (lines 20-23), then ReceiveNotification reads the message body and deserializes it into Notification with JsonConvert.DeserializeObject without validating the resulting values (lines 64-70). Queue writers can therefore supply untrusted JSON that is accepted as application notification data. Json.NET uses a fixed target type here; no polymorphic TypeNameHandling configuration was identified.
