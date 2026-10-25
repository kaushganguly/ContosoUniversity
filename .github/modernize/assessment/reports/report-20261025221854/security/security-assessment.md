# Security Assessment Report

**Generated:** 2026-10-25T22:25:06.931639+00:00

Minimum CVE severity: **medium**. Static assessment findings are not a penetration-test result.

## Summary

| Metric | Count |
|--------|-------|
| TotalFindings | 20 |
| CveCount | 8 |
| CweCount | 12 |
| TotalRulesAssessed | 59 |
| RulesPassed | 47 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 3 |
| optional | 10 |
| potential | 7 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2020-11022: Potential XSS vulnerability in jQuery
- **Category:** CVE
- **Severity:** optional
- **Story Points:** 1
- **Files:** Scripts\jquery-3.4.1.js:2

[CVE-2020-11022](https://github.com/advisories/GHSA-gxr4-xjj5-5px2): Potential XSS vulnerability in jQuery

Severity: MEDIUM

Affected dependencies:
  - jquery@3.4.1 (Scripts\jquery-3.4.1.js:2); affected range >= 1.12.0, < 3.5.0; first patched version 3.5.0

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

### CVE-2020-11023: Potential XSS vulnerability in jQuery
- **Category:** CVE
- **Severity:** optional
- **Story Points:** 1
- **Files:** Scripts\jquery-3.4.1.js:2

[CVE-2020-11023](https://github.com/advisories/GHSA-jpcq-cgw6-v4j6): Potential XSS vulnerability in jQuery

Severity: MEDIUM

Affected dependencies:
  - jquery@3.4.1 (Scripts\jquery-3.4.1.js:2); affected range >= 1.0.3, < 3.5.0; first patched version 3.5.0

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

### CVE-2021-21252: Regular Expression Denial of Service in jquery-validation
- **Category:** CVE
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Scripts\jquery.validate.js:2

[CVE-2021-21252](https://github.com/advisories/GHSA-jxwx-85vp-gvwm): Regular Expression Denial of Service in jquery-validation

Severity: HIGH

Affected dependencies:
  - jquery-validation@1.17.0 (Scripts\jquery.validate.js:2); affected range < 1.19.3; first patched version 1.19.3

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

### CVE-2022-31147: jquery-validation Regular Expression Denial of Service due to arbitrary input to url2 method
- **Category:** CVE
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** Scripts\jquery.validate.js:2

[CVE-2022-31147](https://github.com/advisories/GHSA-ffmh-x56j-9rc3): jquery-validation Regular Expression Denial of Service due to arbitrary input to url2 method

Severity: HIGH

Affected dependencies:
  - jquery-validation@1.17.0 (Scripts\jquery.validate.js:2); affected range < 1.19.5; first patched version 1.19.5

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass 
- **Category:** CVE
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass 

Severity: HIGH

Affected dependencies:
  - Microsoft.Data.SqlClient@2.1.4 (packages.config:14); affected range < 2.1.7; first patched version 2.1.7

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

### CVE-2024-6485: Bootstrap Cross-Site Scripting (XSS) vulnerability for data-* attributes
- **Category:** CVE
- **Severity:** optional
- **Story Points:** 1
- **Files:** Scripts\bootstrap.js:1

[CVE-2024-6485](https://github.com/advisories/GHSA-vxmc-5x29-h64v): Bootstrap Cross-Site Scripting (XSS) vulnerability for data-* attributes

Severity: MEDIUM

Affected dependencies:
  - bootstrap@3.4.1 (Scripts\bootstrap.js:1); affected range >= 1.4.0, <= 3.4.1; first patched version not supplied; upgrade/remove affected component

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

### CVE-2025-1647: Bootstrap Vulnerable to Cross-Site Scripting in its Popover and Tooltip Components
- **Category:** CVE
- **Severity:** optional
- **Story Points:** 1
- **Files:** Scripts\bootstrap.js:1

[CVE-2025-1647](https://github.com/advisories/GHSA-q58r-hwc8-rm9j): Bootstrap Vulnerable to Cross-Site Scripting in its Popover and Tooltip Components

Severity: MEDIUM

Affected dependencies:
  - bootstrap@3.4.1 (Scripts\bootstrap.js:1); affected range = 3.4.1; first patched version not supplied; upgrade/remove affected component

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

### CVE-2025-3573: jquery-validation vulnerable to Cross-site Scripting
- **Category:** CVE
- **Severity:** optional
- **Story Points:** 1
- **Files:** Scripts\jquery.validate.js:2

[CVE-2025-3573](https://github.com/advisories/GHSA-rrj2-ph5q-jxw2): jquery-validation vulnerable to Cross-site Scripting

Severity: MEDIUM

Affected dependencies:
  - jquery-validation@1.17.0 (Scripts\jquery.validate.js:2); affected range < 1.20.0; first patched version 1.20.0

Recommended fix: upgrade each affected dependency to a patched version outside the advisory range. Bundled script versions are taken from actual source headers, not the newer packages.config declarations. NuGet CLI failed because Microsoft.WebApplication.targets is missing; packages.config was used, so unlisted transitive dependencies could not be verified.

Assessment limitations: GitHub CLI authentication was unavailable; GitHub advisory REST requests succeeded unauthenticated, with no failed batches observed. Findings establish vulnerable installed versions, not proof that each vulnerable library feature is exercised. The failed NuGet CLI inventory prevents assurance of complete transitive/runtime dependency coverage; NOT_FOUND or absent advisories must not be interpreted as an all-clear.

## CWE Findings (Code-Level Vulnerabilities)

### CWE-606: Unchecked Input for Loop Condition
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 3
- **Files:** Scripts\notifications.js:103-120, Controllers\NotificationsController.cs:20-27

NotificationSystem.limitNotifications loops while the DOM contains more than five notifications (lines 115-120). closeNotification schedules removal with setTimeout (lines 107-111), so no element is removed synchronously. Re-querying returns the same count and the while loop never exits, preventing the timeout callbacks from executing and freezing the browser. GetNotifications returns up to ten queue-controlled notifications, so six pending messages trigger the fault during forEach display.

### CWE-772: Missing Release of Resource after Effective Lifetime
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 3
- **Files:** Services\NotificationService.cs:55-61, Services\NotificationService.cs:74-76

NotificationService.SendNotification constructs System.Messaging.Message at line 55 and sends it at line 61 without disposing it. ReceiveNotification similarly receives a disposable Message at line 74 and returns deserialized content at line 76 without disposing the Message. Only the MessageQueue is disposed by NotificationService.Dispose; per-message unmanaged resources are left until nondeterministic finalization under repeated notification traffic.

### CWE-835: Loop with Unreachable Exit Condition ('Infinite Loop')
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 3
- **Files:** Scripts\notifications.js:103-120, Controllers\NotificationsController.cs:20-27

NotificationSystem.limitNotifications loops while the DOM contains more than five notifications (lines 115-120). closeNotification schedules removal with setTimeout (lines 107-111), so no element is removed synchronously. Re-querying returns the same count and the while loop never exits, preventing the timeout callbacks from executing and freezing the browser. GetNotifications returns up to ten queue-controlled notifications, so six pending messages trigger the fault during forEach display.

### CWE-662: Improper Synchronization
- **Category:** Concurrency & Synchronization
- **Severity:** potential
- **Story Points:** 8
- **Files:** Services\NotificationService.cs:19-27, Controllers\BaseController.cs:12

Every BaseController instance constructs NotificationService. The service separately checks MessageQueue.Exists at line 20 and calls MessageQueue.Create at line 22 for the same configured private queue, without synchronization or handling the already-created race. Two concurrent first requests can both observe a missing queue; one creates it and the other receives a queue-already-exists exception during controller field initialization. Constructor failure is outside the action-level exception handlers and fails that request. This is a first-use queue initialization availability race, not a claim that MSMQ Send/Receive is inherently unsynchronized.

### CWE-820: Missing Synchronization
- **Category:** Concurrency & Synchronization
- **Severity:** potential
- **Story Points:** 8
- **Files:** Services\NotificationService.cs:19-27, Controllers\BaseController.cs:12

Every BaseController instance constructs NotificationService. The service separately checks MessageQueue.Exists at line 20 and calls MessageQueue.Create at line 22 for the same configured private queue, without synchronization or handling the already-created race. Two concurrent first requests can both observe a missing queue; one creates it and the other receives a queue-already-exists exception during controller field initialization. Constructor failure is outside the action-level exception handlers and fails that request. This is a first-use queue initialization availability race, not a claim that MSMQ Send/Receive is inherently unsynchronized.

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services\NotificationService.cs:20-23

NotificationService constructor creates the private MSMQ queue and grants Everyone MessageQueueAccessRights.FullControl at line 23. Any local principal with MSMQ access is permitted to inject, consume or delete notifications and alter queue permissions. This is a critical integrity boundary because queue fields are returned to web clients and rendered as HTML.

### CWE-778: Insufficient Logging
- **Category:** Credentials & Secrets
- **Severity:** potential
- **Story Points:** 3
- **Files:** Controllers\CoursesController.cs:227-240, Controllers\BaseController.cs:28-34, Services\NotificationService.cs:63-66

CoursesController.DeleteConfirmed deletes the server-side file at line 234 without a durable security audit; failures are only sent to Debug.WriteLine at line 240. Entity notifications use the constant actor System (BaseController line 28), and failed notification sends are swallowed after Debug.WriteLine (NotificationService lines 63-66). No configured persistent audit sink or caller identity accompanies the destructive operation, preventing attribution and reliable investigation of arbitrary-file deletion.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers\CoursesController.cs:130, Controllers\CoursesController.cs:170-175

CoursesController.Edit binds TeachingMaterialImagePath from the request (line 130) and passes it to Server.MapPath (line 172), then File.Delete (line 175), without restricting the resolved path to Uploads\TeachingMaterials. A valid small allowed-extension upload triggers deletion. Rooted virtual paths such as ~/Web.config, and relative traversal within the application such as ~/Uploads/TeachingMaterials/../../Web.config, can target arbitrary writable application files. File deletion is bounded by ASP.NET MapPath application-root restrictions and worker-process permissions, not a claimed OS-root escape.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers\CoursesController.cs:130, Controllers\CoursesController.cs:170-175

CoursesController.Edit binds TeachingMaterialImagePath from the request (line 130) and passes it to Server.MapPath (line 172), then File.Delete (line 175), without restricting the resolved path to Uploads\TeachingMaterials. A valid small allowed-extension upload triggers deletion. Rooted virtual paths such as ~/Web.config, and relative traversal within the application such as ~/Uploads/TeachingMaterials/../../Web.config, can target arbitrary writable application files. File deletion is bounded by ASP.NET MapPath application-root restrictions and worker-process permissions, not a claimed OS-root escape.

### CWE-36: Absolute Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers\CoursesController.cs:130, Controllers\CoursesController.cs:170-175

CoursesController.Edit binds TeachingMaterialImagePath from the request (line 130) and passes it to Server.MapPath (line 172), then File.Delete (line 175), without restricting the resolved path to Uploads\TeachingMaterials. A valid small allowed-extension upload triggers deletion. Rooted virtual paths such as ~/Web.config, and relative traversal within the application such as ~/Uploads/TeachingMaterials/../../Web.config, can target arbitrary writable application files. File deletion is bounded by ASP.NET MapPath application-root restrictions and worker-process permissions, not a claimed OS-root escape.

### CWE-79: Improper Neutralization of Input During Web Page Generation ('Cross-site Scripting')
- **Category:** Injection Attacks
- **Severity:** optional
- **Story Points:** 8
- **Files:** Scripts\notifications.js:80-84, Services\NotificationService.cs:23, Services\NotificationService.cs:74-76

NotificationSystem.showNotification concatenates Message, EntityType, Operation and CreatedBy directly into innerHTML at lines 80-84 without HTML encoding. NotificationService.ReceiveNotification accepts queue JSON at lines 74-76, and newly created queues grant Everyone FullControl at line 23. A local principal able to access MSMQ can enqueue a string-serialized Notification JSON containing HTML with an event handler; polling browsers execute that markup when the notification is returned. Normal MVC request validation is not assumed bypassed; this confirmed source is the permissive queue trust boundary.

### CWE-99: Improper Control of Resource Identifiers ('Resource Injection')
- **Category:** Injection Attacks
- **Severity:** potential
- **Story Points:** 3
- **Files:** Controllers\CoursesController.cs:130, Controllers\CoursesController.cs:172-175

CoursesController.Edit uses the model-bound TeachingMaterialImagePath as the resource identifier in Server.MapPath and File.Delete without constraining it to the uploads directory. A valid small image upload plus an attacker-selected application virtual path can delete writable application files outside the intended teaching-material resources.

## Coverage and limitations

All six CWE categories were assessed sequentially (59 rules). Dependency analysis used packages.config and actual bundled JavaScript versions because automatic NuGet enumeration could not load the legacy web application build targets. Advisory matches establish affected versions; runtime exploitability was not verified. NOT_FOUND means no confirmed match in this static review, not proof of absence. Multiple CWE identifiers may describe the same underlying defect. No vulnerabilities were remediated as part of this assessment.
