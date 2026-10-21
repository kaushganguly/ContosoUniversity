# Security Assessment Report

**Generated:** 2026-10-21T01:33:18.123051Z

**Minimum CVE severity:** high (high and critical included).

## Scope and Limitations

Static assessment of the application source and all 45 pinned packages in packages.config. Dependency inventory used packages.config because dotnet list package could not load Microsoft.WebApplication.targets. Dependency advisories were checked against GitHub advisories. No live IIS/MSMQ exploitation or native-binary analysis was performed. NOT_FOUND means no evidence was identified by this assessment, not a guarantee of absence. Some CWE classifications share a root cause; finding counts are not counts of independently exploitable defects.

## Summary

| Metric | Count |
|--------|-------|
| Total Findings | 9 |
| CVE Vulnerabilities | 1 |
| CWE Vulnerabilities | 8 |
| Total Rules Assessed | 59 |
| Rules Passed | 51 |

### By Severity

| Severity | Count |
|----------|-------|
| mandatory | 1 |
| optional | 4 |
| potential | 4 |

## CVE Findings (Dependency Vulnerabilities)

### CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass
- **Category:** CVE
- **Severity:** mandatory
- **Story Points:** 1
- **Files:** packages.config:14

[CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7): Microsoft.Data.SqlClient and System.Data.SqlClient SQL Data Provider Security Feature Bypass Vulnerability

Severity: HIGH

Affected dependency: Microsoft.Data.SqlClient:2.1.4, declared at packages.config:14; affected range < 2.1.7. SQL provider security-feature bypass requires an attacker able to intercept database traffic. This is a verified dependency exposure, not a demonstrated runtime compromise.

Recommended fix: Upgrade Microsoft.Data.SqlClient to 2.1.7 or a supported patched release; enforce encrypted SQL connections and certificate validation. Dependency inventory used packages.config because dotnet list package failed on missing Microsoft.WebApplication.targets. All 45 pinned packages were checked against GitHub advisories, including individual verification queries.


## CWE Findings (Code-Level Vulnerabilities)

### CWE-606: Unchecked Input for Loop Condition
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 3
- **Files:** Scripts\notifications.js:49-53, Scripts\notifications.js:99-120, Controllers\NotificationsController.cs:19-27

The count of externally triggered queued notifications controls the while condition in NotificationSystem.limitNotifications (116). The endpoint supplies batches of up to ten (NotificationsController 19-27) although the UI limit is five. More than five rendered entries drives an unbounded synchronous iteration because closeNotification defers all removals to timers. This is the same client denial-of-service defect as CWE-835, not an additional independent issue.

### CWE-835: Loop with Unreachable Exit Condition ('Infinite Loop')
- **Category:** Code Quality
- **Severity:** potential
- **Story Points:** 3
- **Files:** Scripts\notifications.js:49-53, Scripts\notifications.js:99-120, Controllers\NotificationsController.cs:19-27

NotificationSystem.limitNotifications loops while the DOM contains more than five notifications (114-120). closeNotification only schedules DOM removal using setTimeout (103-111); the synchronous loop immediately re-queries the unchanged DOM, so its exit condition cannot become false and queued removals cannot run. GetNotifications can return ten messages and the fetch handler renders them synchronously. Once a victim receives at least six queued notifications, the browser main thread hangs. A caller can generate queue entries through ordinary anonymous CRUD actions with valid form tokens, or a local queue writer can enqueue messages. This establishes a browser denial of service without relying on injected HTML.

### CWE-732: Incorrect Permission Assignment for Critical Resource
- **Category:** Credentials & Secrets
- **Severity:** optional
- **Story Points:** 5
- **Files:** Services\NotificationService.cs:20-23, Services\NotificationService.cs:70-76

NotificationService constructor grants Everyone MessageQueueAccessRights.FullControl on newly created notification queues (20-23). Any local principal with queue access can read/remove notifications, inject forged Notification messages consumed by browsers, or change the queue ACL/delete the queue. These capabilities cross the intended producer/consumer trust boundary. Exploitability requires access to the MSMQ host; remote anonymous queue access is not assumed. The setting is applied only when the queue is first created.

### CWE-778: Insufficient Logging
- **Category:** Credentials & Secrets
- **Severity:** potential
- **Story Points:** 3
- **Files:** Controllers\CoursesController.cs:169-175, Controllers\CoursesController.cs:226-240, Controllers\BaseController.cs:24-29, Services\NotificationService.cs:48-50, Controllers\NotificationsController.cs:19-23

Security-critical teaching-material file deletion in CoursesController.Edit (169-175) and DeleteConfirmed (226-235) records neither the target path nor actor in an audit record. Only failure text is written to Debug (240); successful deletion emits a generic entity notification. BaseController hardcodes CreatedBy to System (28), so even that message has no caller attribution, and GetNotifications destructively receives messages (19-23), leaving no persistent audit trail. A caller exploiting the user-controlled deletion target can remove writable application files without an attributable file-deletion record. This is tied to the confirmed file-deletion primitive rather than a general preference for more application logging.

### CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 8
- **Files:** Controllers\CoursesController.cs:130, Controllers\CoursesController.cs:170-175, Models\Course.cs:21-23

CoursesController.Edit binds TeachingMaterialImagePath from the POST body and passes it directly to Server.MapPath and File.Delete (170-175), rather than retrieving a trusted stored upload path. A caller with a valid anti-forgery token can submit a valid small image and TeachingMaterialImagePath=~/Web.config to delete application files writable by the application identity outside Uploads/TeachingMaterials. No controller or global authorization gate prevents anonymous callers from obtaining the form token. Impact is arbitrary application-file deletion within the identity permissions; MapPath does not imply access beyond the application root.

### CWE-23: Relative Path Traversal
- **Category:** File & Path Security
- **Severity:** optional
- **Story Points:** 5
- **Files:** Controllers\CoursesController.cs:130, Controllers\CoursesController.cs:170-175, Models\Course.cs:21-23

The same CoursesController.Edit POST path (130, 170-175) accepts TeachingMaterialImagePath=~/Uploads/TeachingMaterials/../../Web.config. MapPath normalizes the dot segments to an application file outside the intended upload directory; File.Delete uses the result without a containment check. A valid image and form anti-forgery token are required, and the targeted file must be writable by the application identity.

### CWE-79: Improper Neutralization of Input During Web Page Generation ('Cross-site Scripting')
- **Category:** Injection Attacks
- **Severity:** optional
- **Story Points:** 8
- **Files:** Services\NotificationService.cs:20-31, Services\NotificationService.cs:70-76, Controllers\NotificationsController.cs:36-40, Scripts\notifications.js:80-87, Views\Shared\_Layout.cshtml

NotificationService creates its MSMQ queue with Everyone FullControl (23). A local principal with queue access can enqueue an XML-formatted string containing Notification JSON whose Message contains attacker-controlled HTML with an event handler. ReceiveNotification deserializes that string into a Notification, GetNotifications returns it, and showNotification inserts Message, Operation, EntityType and CreatedBy into innerHTML (80-87). When another user polls that message, the browser interprets attacker markup in the application origin. This is a queue-writer-to-browser stored-XSS chain; normal HTTP name/title submission may be blocked by ASP.NET request validation and is not assumed to be an exploitable source.

### CWE-99: Improper Control of Resource Identifiers ('Resource Injection')
- **Category:** Injection Attacks
- **Severity:** potential
- **Story Points:** 3
- **Files:** Controllers\CoursesController.cs:130, Controllers\CoursesController.cs:170-175

CoursesController.Edit binds the resource identifier TeachingMaterialImagePath from user input, maps it with Server.MapPath and deletes the identified file without checking that it identifies a teaching-material upload. An anonymous caller holding a form anti-forgery token can submit a valid image together with ~/Web.config to target application files writable by the process. This is the same underlying issue reported under CWE-22/23, not an additional independent vulnerability.

