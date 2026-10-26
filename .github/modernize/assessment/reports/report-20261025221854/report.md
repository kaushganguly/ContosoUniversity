# ContosoUniversity

## Summary

| Metric | Value |
|--------|-------|
| Total Issues | 26 |
| Mandatory Blockers | 5 |
| Potential Issues | 9 |

## Component Information

| Property | Value |
|----------|-------|
| Language | C# |
| Frameworks | .NETFramework,Version=v4.8 |
| Build tools | MSBuild |

## Cloud Readiness Issues

| Issue Name | Criticality | Story Points | Occurrences |
|------------|-------------|--------------|-------------|
| MSMQ usage is detected | Mandatory | 3 | [12](#MSMQ_usage_is_detected) |
| Windows authentication detected | Mandatory | 3 | [1](#Windows_authentication_detected) |
| Local or network IO operations detected | Potential | 3 | [8](#Local_or_network_IO_operations_detected) |
| SQL database connection detected | Potential | 3 | [1](#SQL_database_connection_detected) |
| Connection strings without configuration builders detected | Optional | 3 | [2](#Connection_strings_without_configuration_builders_detected) |
| Static content detected | Optional | 3 | [1](#Static_content_detected) |

### Issue Details

<details id="MSMQ_usage_is_detected">
<summary><b>MSMQ usage is detected</b> — affected files</summary>

- `Services\NotificationService.cs (line 21, col 25)`
- `Services\NotificationService.cs (line 26, col 29)`
- `Services\NotificationService.cs (line 30, col 35)`
- `Services\NotificationService.cs (line 22, col 50)`
- `Services\NotificationService.cs (line 19, col 17)`
- `Services\NotificationService.cs (line 11, col 25)`
- `Services\NotificationService.cs (line 77, col 19)`
- `Services\NotificationService.cs (line 77, col 79)`
- `Services\NotificationService.cs (line 73, col 16)`
- `Services\NotificationService.cs (line 54, col 16)`
- `Services\NotificationService.cs (line 54, col 34)`
- `Services\NotificationService.cs (line 57, col 31)`

</details>

<details id="Windows_authentication_detected">
<summary><b>Windows authentication detected</b> — affected files</summary>

- `Web.config`

</details>

<details id="Local_or_network_IO_operations_detected">
<summary><b>Local or network IO operations detected</b> — affected files</summary>

- `Controllers\CoursesController.cs (line 161, col 28)`
- `Controllers\CoursesController.cs (line 78, col 28)`
- `Controllers\CoursesController.cs (line 159, col 29)`
- `Controllers\CoursesController.cs (line 76, col 29)`
- `Controllers\CoursesController.cs (line 229, col 30)`
- `Controllers\CoursesController.cs (line 172, col 42)`
- `Controllers\CoursesController.cs (line 233, col 34)`
- `Controllers\CoursesController.cs (line 174, col 42)`

</details>

<details id="SQL_database_connection_detected">
<summary><b>SQL database connection detected</b> — affected files</summary>

- `Web.config`

</details>

<details id="Connection_strings_without_configuration_builders_detected">
<summary><b>Connection strings without configuration builders detected</b> — affected files</summary>

- `Web.config`

</details>

<details id="Static_content_detected">
<summary><b>Static content detected</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

## DotNET Upgrade Issues [View Details](scenarios/dotnet-version-upgrade/assessment.md)

| Issue Category | Criticality | Story Points |
|----------------|-------------|--------------|
| Binary incompatible for selected .NET version | Mandatory | 1 |
| NuGet package functionality is included with framework reference | Mandatory | 1 |
| System.Web.Optimization bundling and minification is not supported in .NET Core and should be replaced with actual html tags pointing to content files | Mandatory | 1 |
| Manual redirect conflicts with auto-generated version | Mandatory | 1 |
| Routes registration via RouteCollection is not supported in .NET Core and needs to be converted to the route mappings on the application object | Mandatory | 1 |
| NuGet package is incompatible | Mandatory | 1 |
| Project file needs to be converted to SDK-style | Mandatory | 1 |
| Project's target framework(s) needs to be changed | Mandatory | 1 |
| Convert application initialization code from Global.asax.cs to .NET Core and clean up Global.asax.cs | Mandatory | 1 |
| Convert System.Messaging to MSMQ in .NET Core | Mandatory | 1 |
| MSMQ & Message Queuing | Mandatory | 2 |
| Legacy Configuration System | Mandatory | 2 |
| ASP.NET Framework (System.Web) | Mandatory | 4 |
| Source incompatible for selected .NET version | Potential | 1 |
| NuGet package upgrade is recommended | Potential | 1 |
| Binding redirect forces version downgrade | Potential | 1 |
| NuGet package is deprecated | Optional | 1 |
| NuGet package contains security vulnerability | Optional | 1 |

### Issue Details

<details>
<summary><b>Binary incompatible for selected .NET version</b> — affected files</summary>

- `Services\NotificationService.cs (line 116, col 12)`
- `Services\NotificationService.cs (line 71, col 12)`
- `Services\NotificationService.cs (line 74, col 16)`
- `Services\NotificationService.cs (line 73, col 16)`
- `Services\NotificationService.cs (line 60, col 16)`
- `Services\NotificationService.cs (line 54, col 16)`
- `Services\NotificationService.cs (line 30, col 12)`
- `Services\NotificationService.cs (line 26, col 16)`
- `Services\NotificationService.cs (line 22, col 16)`
- `Services\NotificationService.cs (line 21, col 16)`
- `Services\NotificationService.cs (line 19, col 12)`
- `Services\NotificationService.cs (line 11, col 38)`
- `Global.asax.cs (line 17, col 12)`
- `App_Start\RouteConfig.cs (line 7, col 8)`

</details>

<details>
<summary><b>NuGet package functionality is included with framework reference</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

<details>
<summary><b>System.Web.Optimization bundling and minification is not supported in .NET Core and should be replaced with actual html tags pointing to content files</b> — affected files</summary>

- `Views\Courses\Create.cshtml`
- `Views\Courses\Edit.cshtml`
- `Views\Departments\Create.cshtml`
- `Views\Departments\Edit.cshtml`
- `Views\Instructors\Create.cshtml`
- `Views\Instructors\Edit.cshtml`
- `Views\Shared\_Layout.cshtml`
- `Views\Students\Create.cshtml`
- `Views\Students\Edit.cshtml`

</details>

<details>
<summary><b>Manual redirect conflicts with auto-generated version</b> — affected files</summary>

- `Web.config`

</details>

<details>
<summary><b>Routes registration via RouteCollection is not supported in .NET Core and needs to be converted to the route mappings on the application object</b> — affected files</summary>

- `Global.asax.cs`
- `App_Start\RouteConfig.cs`

</details>

<details>
<summary><b>NuGet package is incompatible</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

<details>
<summary><b>Project file needs to be converted to SDK-style</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

<details>
<summary><b>Project's target framework(s) needs to be changed</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

<details>
<summary><b>Convert application initialization code from Global.asax.cs to .NET Core and clean up Global.asax.cs</b> — affected files</summary>

- `Global.asax.cs`

</details>

<details>
<summary><b>Convert System.Messaging to MSMQ in .NET Core</b> — affected files</summary>

- `Services\NotificationService.cs`

</details>

<details>
<summary><b>Source incompatible for selected .NET version</b> — affected files</summary>

- `Services\NotificationService.cs (line 73, col 16)`
- `Services\NotificationService.cs (line 16, col 12)`
- `Data\SchoolContextFactory.cs (line 9, col 12)`
- `Controllers\CoursesController.cs (line 127, col 8)`
- `Controllers\CoursesController.cs (line 179, col 24)`
- `Controllers\CoursesController.cs (line 148, col 20)`
- `Controllers\CoursesController.cs (line 138, col 20)`
- `Controllers\CoursesController.cs (line 134, col 16)`
- `Controllers\CoursesController.cs (line 44, col 8)`
- `Controllers\CoursesController.cs (line 86, col 24)`
- `Controllers\CoursesController.cs (line 65, col 20)`
- `Controllers\CoursesController.cs (line 55, col 20)`
- `Controllers\CoursesController.cs (line 51, col 16)`
- `Global.asax.cs (line 26, col 12)`
- `Global.asax.cs (line 11, col 34)`

</details>

<details>
<summary><b>NuGet package upgrade is recommended</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

<details>
<summary><b>Binding redirect forces version downgrade</b> — affected files</summary>

- `Web.config`

</details>

<details>
<summary><b>NuGet package is deprecated</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

<details>
<summary><b>NuGet package contains security vulnerability</b> — affected files</summary>

- `ContosoUniversity.csproj`

</details>

## Security Issues

> **Note:** These issues were generated by AI and may contain inaccuracies or incomplete information. Please review carefully.

| Issue Name | Criticality | Story Points | Files |
|------------|-------------|--------------|-------|
| CVE-2021-21252: Regular Expression Denial of Service in jquery-validation | Mandatory | 1 | [1](#CVE-2021-21252_Regular_Expression_Denial_of_Service_in_jquery-validation) |
| CVE-2022-31147: jquery-validation Regular Expression Denial of Service due to arbitrary input to url2 method | Mandatory | 1 | [1](#CVE-2022-31147_jquery-validation_Regular_Expression_Denial_of_Service_due_to_arbitrary_input_to_url2_method) |
| CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass  | Mandatory | 1 | [1](#CVE-2024-0056_Microsoft_Data_SqlClient_and_System_Data_SqlClient_vulnerable_to_SQL_Data_Provider_Security_Feature_Bypass) |
| CWE-662: Improper Synchronization | Potential | 8 | [2](#CWE-662_Improper_Synchronization) |
| CWE-820: Missing Synchronization | Potential | 8 | [2](#CWE-820_Missing_Synchronization) |
| CWE-606: Unchecked Input for Loop Condition | Potential | 3 | [2](#CWE-606_Unchecked_Input_for_Loop_Condition) |
| CWE-772: Missing Release of Resource after Effective Lifetime | Potential | 3 | [2](#CWE-772_Missing_Release_of_Resource_after_Effective_Lifetime) |
| CWE-835: Loop with Unreachable Exit Condition ('Infinite Loop') | Potential | 3 | [2](#CWE-835_Loop_with_Unreachable_Exit_Condition_Infinite_Loop) |
| CWE-778: Insufficient Logging | Potential | 3 | [3](#CWE-778_Insufficient_Logging) |
| CWE-99: Improper Control of Resource Identifiers ('Resource Injection') | Potential | 3 | [2](#CWE-99_Improper_Control_of_Resource_Identifiers_Resource_Injection) |
| CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal') | Optional | 8 | [2](#CWE-22_Improper_Limitation_of_a_Pathname_to_a_Restricted_Directory_Path_Traversal) |
| CWE-79: Improper Neutralization of Input During Web Page Generation ('Cross-site Scripting') | Optional | 8 | [3](#CWE-79_Improper_Neutralization_of_Input_During_Web_Page_Generation_Cross-site_Scripting) |
| CWE-732: Incorrect Permission Assignment for Critical Resource | Optional | 5 | [1](#CWE-732_Incorrect_Permission_Assignment_for_Critical_Resource) |
| CWE-23: Relative Path Traversal | Optional | 5 | [2](#CWE-23_Relative_Path_Traversal) |
| CWE-36: Absolute Path Traversal | Optional | 5 | [2](#CWE-36_Absolute_Path_Traversal) |
| CVE-2020-11022: Potential XSS vulnerability in jQuery | Optional | 1 | [1](#CVE-2020-11022_Potential_XSS_vulnerability_in_jQuery) |
| CVE-2020-11023: Potential XSS vulnerability in jQuery | Optional | 1 | [1](#CVE-2020-11023_Potential_XSS_vulnerability_in_jQuery) |
| CVE-2024-6485: Bootstrap Cross-Site Scripting (XSS) vulnerability for data-* attributes | Optional | 1 | [1](#CVE-2024-6485_Bootstrap_Cross-Site_Scripting_XSS_vulnerability_for_data-_attributes) |
| CVE-2025-1647: Bootstrap Vulnerable to Cross-Site Scripting in its Popover and Tooltip Components | Optional | 1 | [1](#CVE-2025-1647_Bootstrap_Vulnerable_to_Cross-Site_Scripting_in_its_Popover_and_Tooltip_Components) |
| CVE-2025-3573: jquery-validation vulnerable to Cross-site Scripting | Optional | 1 | [1](#CVE-2025-3573_jquery-validation_vulnerable_to_Cross-site_Scripting) |

### Security Issue Details

<details id="CVE-2021-21252_Regular_Expression_Denial_of_Service_in_jquery-validation">
<summary><b>CVE-2021-21252: Regular Expression Denial of Service in jquery-validation</b> — affected files</summary>

- `Scripts\jquery.validate.js:2`

</details>

<details id="CVE-2022-31147_jquery-validation_Regular_Expression_Denial_of_Service_due_to_arbitrary_input_to_url2_method">
<summary><b>CVE-2022-31147: jquery-validation Regular Expression Denial of Service due to arbitrary input to url2 method</b> — affected files</summary>

- `Scripts\jquery.validate.js:2`

</details>

<details id="CVE-2024-0056_Microsoft_Data_SqlClient_and_System_Data_SqlClient_vulnerable_to_SQL_Data_Provider_Security_Feature_Bypass">
<summary><b>CVE-2024-0056: Microsoft.Data.SqlClient and System.Data.SqlClient vulnerable to SQL Data Provider Security Feature Bypass </b> — affected files</summary>

- `packages.config:14`

</details>

<details id="CWE-662_Improper_Synchronization">
<summary><b>CWE-662: Improper Synchronization</b> — affected files</summary>

- `Services\NotificationService.cs:19-27`
- `Controllers\BaseController.cs:12`

</details>

<details id="CWE-820_Missing_Synchronization">
<summary><b>CWE-820: Missing Synchronization</b> — affected files</summary>

- `Services\NotificationService.cs:19-27`
- `Controllers\BaseController.cs:12`

</details>

<details id="CWE-606_Unchecked_Input_for_Loop_Condition">
<summary><b>CWE-606: Unchecked Input for Loop Condition</b> — affected files</summary>

- `Scripts\notifications.js:103-120`
- `Controllers\NotificationsController.cs:20-27`

</details>

<details id="CWE-772_Missing_Release_of_Resource_after_Effective_Lifetime">
<summary><b>CWE-772: Missing Release of Resource after Effective Lifetime</b> — affected files</summary>

- `Services\NotificationService.cs:55-61`
- `Services\NotificationService.cs:74-76`

</details>

<details id="CWE-835_Loop_with_Unreachable_Exit_Condition_Infinite_Loop">
<summary><b>CWE-835: Loop with Unreachable Exit Condition ('Infinite Loop')</b> — affected files</summary>

- `Scripts\notifications.js:103-120`
- `Controllers\NotificationsController.cs:20-27`

</details>

<details id="CWE-778_Insufficient_Logging">
<summary><b>CWE-778: Insufficient Logging</b> — affected files</summary>

- `Controllers\CoursesController.cs:227-240`
- `Controllers\BaseController.cs:28-34`
- `Services\NotificationService.cs:63-66`

</details>

<details id="CWE-99_Improper_Control_of_Resource_Identifiers_Resource_Injection">
<summary><b>CWE-99: Improper Control of Resource Identifiers ('Resource Injection')</b> — affected files</summary>

- `Controllers\CoursesController.cs:130`
- `Controllers\CoursesController.cs:172-175`

</details>

<details id="CWE-22_Improper_Limitation_of_a_Pathname_to_a_Restricted_Directory_Path_Traversal">
<summary><b>CWE-22: Improper Limitation of a Pathname to a Restricted Directory ('Path Traversal')</b> — affected files</summary>

- `Controllers\CoursesController.cs:130`
- `Controllers\CoursesController.cs:170-175`

</details>

<details id="CWE-79_Improper_Neutralization_of_Input_During_Web_Page_Generation_Cross-site_Scripting">
<summary><b>CWE-79: Improper Neutralization of Input During Web Page Generation ('Cross-site Scripting')</b> — affected files</summary>

- `Scripts\notifications.js:80-84`
- `Services\NotificationService.cs:23`
- `Services\NotificationService.cs:74-76`

</details>

<details id="CWE-732_Incorrect_Permission_Assignment_for_Critical_Resource">
<summary><b>CWE-732: Incorrect Permission Assignment for Critical Resource</b> — affected files</summary>

- `Services\NotificationService.cs:20-23`

</details>

<details id="CWE-23_Relative_Path_Traversal">
<summary><b>CWE-23: Relative Path Traversal</b> — affected files</summary>

- `Controllers\CoursesController.cs:130`
- `Controllers\CoursesController.cs:170-175`

</details>

<details id="CWE-36_Absolute_Path_Traversal">
<summary><b>CWE-36: Absolute Path Traversal</b> — affected files</summary>

- `Controllers\CoursesController.cs:130`
- `Controllers\CoursesController.cs:170-175`

</details>

<details id="CVE-2020-11022_Potential_XSS_vulnerability_in_jQuery">
<summary><b>CVE-2020-11022: Potential XSS vulnerability in jQuery</b> — affected files</summary>

- `Scripts\jquery-3.4.1.js:2`

</details>

<details id="CVE-2020-11023_Potential_XSS_vulnerability_in_jQuery">
<summary><b>CVE-2020-11023: Potential XSS vulnerability in jQuery</b> — affected files</summary>

- `Scripts\jquery-3.4.1.js:2`

</details>

<details id="CVE-2024-6485_Bootstrap_Cross-Site_Scripting_XSS_vulnerability_for_data-_attributes">
<summary><b>CVE-2024-6485: Bootstrap Cross-Site Scripting (XSS) vulnerability for data-* attributes</b> — affected files</summary>

- `Scripts\bootstrap.js:1`

</details>

<details id="CVE-2025-1647_Bootstrap_Vulnerable_to_Cross-Site_Scripting_in_its_Popover_and_Tooltip_Components">
<summary><b>CVE-2025-1647: Bootstrap Vulnerable to Cross-Site Scripting in its Popover and Tooltip Components</b> — affected files</summary>

- `Scripts\bootstrap.js:1`

</details>

<details id="CVE-2025-3573_jquery-validation_vulnerable_to_Cross-site_Scripting">
<summary><b>CVE-2025-3573: jquery-validation vulnerable to Cross-site Scripting</b> — affected files</summary>

- `Scripts\jquery.validate.js:2`

</details>

---

## Codebase Insights

> **Note:** These documents are generated by AI and may contain inaccuracies or incomplete information. Please review carefully.

> **Codebase Insights aren't available yet.**
>
> These documents are generated when assessment runs with **Full analysis** coverage. Re-run the assessment and set `analysisCoverage: full` to enable them.

[Share feedback](https://aka.ms/ghcp-appmod/feedback)
