# Security Assessment Report

**Generated:** 2026-11-19T11:50:23.3340335Z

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

### CVE-2024-0056: Microsoft.Data.SqlClient SQL Data Provider Security Feature Bypass
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): SQL Data Provider Security Feature Bypass. Severity: HIGH. Microsoft.Data.SqlClient 2.1.4 is affected by the vulnerable version range below 2.1.7. Recommended fix: upgrade to 2.1.7 or a later patched version.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services/NotificationService.cs

NotificationService constructor creates the MSMQ queue and assigns MessageQueueAccessRights.FullControl to Everyone (line 23), allowing all local users to modify the security-critical notification queue.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers/CoursesController.cs

CoursesController.Edit binds TeachingMaterialImagePath from the request (line 130), persists it when no upload replaces it (lines 191-192), and DeleteConfirmed maps that value and deletes the resulting file (lines 227-234). The path is not constrained to Uploads/TeachingMaterials, allowing a supplied virtual path to address files outside that intended directory.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers/CoursesController.cs

CoursesController.Edit binds and persists the caller-controlled TeachingMaterialImagePath (lines 130, 191-192); DeleteConfirmed passes it directly to Server.MapPath and File.Delete (lines 229-234). Relative traversal segments are not rejected or checked against the TeachingMaterials directory before deletion.
