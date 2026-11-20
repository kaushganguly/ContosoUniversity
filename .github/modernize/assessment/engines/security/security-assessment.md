# Security Assessment Report

**Generated:** 2026-11-20T10:38:21.4079848Z

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 6 |
| CVE Vulnerabilities | 1 |
| CWE Vulnerabilities | 5 |
| Total Rules Assessed | 59 |
| Rules Passed | 54 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 2 |
| optional | 4 |
| potential | 0 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass 
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass 

Severity: HIGH

Affected dependencies:
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14; vulnerable range < 2.1.7; first patched )
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14; vulnerable range >= 3.0.0, < 3.1.5; first patched )
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14; vulnerable range >= 4.0.0, < 4.0.5; first patched )
  - Microsoft.Data.SqlClient:2.1.4 (declared at packages.config:14; vulnerable range >= 5.0.0, < 5.1.3; first patched )

## CWE Findings (Code-Level Vulnerabilities)

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services/NotificationService.cs:23

NotificationService sets the newly created MSMQ queue permission for the broad Everyone principal to MessageQueueAccessRights.FullControl. This permits unintended local actors to read, send, delete, or change permissions on a security-sensitive notification queue.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory (Path Traversal)
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs:155-175

CoursesController.Edit accepts TeachingMaterialImagePath through model binding. When a replacement upload is present, the action passes that externally supplied path to Server.MapPath and deletes the resolved file without checking that the resolved path remains under Uploads/TeachingMaterials. A crafted relative traversal path can therefore target files outside the intended upload directory.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers/CoursesController.cs:155-175

CoursesController.Edit binds TeachingMaterialImagePath from the request and later calls Server.MapPath(course.TeachingMaterialImagePath) before deleting the file. The path is not normalized and checked against the upload root, so relative sequences such as ../ can escape the intended directory.

### CWE-79: Improper Neutralization of Input During Web Page Generation ('Cross-site Scripting')
- **Category:** Injection Attacks
- **Severity:** optional
- **Story Points:** 8
- **Files:** Scripts/notifications.js:80-84, Controllers/StudentsController.cs:113-116, Services/NotificationService.cs:40-45

showNotification inserts notification.Operation, notification.EntityType, notification.Message, and notification.CreatedBy into notificationEl.innerHTML without HTML encoding. Student names are request-bound and included in the persisted queue message, so stored user input can execute in the browser of users viewing notifications.

### CWE-502: Deserialization of Untrusted Data
- **Category:** Injection Attacks
- **Severity:** mandatory
- **Story Points:** 13
- **Files:** Services/NotificationService.cs:20-24, Services/NotificationService.cs:68-76

NotificationService grants Everyone FullControl on a newly created MSMQ queue and later deserializes message bodies using JsonConvert.DeserializeObject<Notification> without validating the resulting object. A local queue writer can supply untrusted JSON consumed by the application.

