## Rulebook Compliance

This is a plan-coverage assessment, not evidence that the migration or controls
have been implemented. Rules whose source technology or precondition is not
present are marked NOT COVERED (not applicable); they are not migration gaps.
Conditional controls are covered as requirements and must be verified when
their preconditions are confirmed during execution.

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | In-scope .NET web apps and custom libraries target .NET 10 | ✅ COVERED | 001 |
| charter.md | Scope excludes desktop, mobile, embedded, standalone data, Node, Python and mainframe workloads | ✅ COVERED | 001–007 — application and backing services only |
| charter.md | Apply policies only when stack and architecture match | ✅ COVERED | 006–007 |
| charter.md | Zero-downtime production cutover | ✅ COVERED | 007 |
| charter.md | Target 90-day waves | ✅ COVERED | 007 |
| charter.md | Preserve declared regulatory and audit posture | ✅ COVERED | 006–007 |
| charter.md | MVC 5/.NET Framework 4.8 refactors to .NET 10 on App Service Linux | ✅ COVERED | 001, 007 |
| charter.md | Containerized stateless apps default to Container Apps; AKS only for specified complexity | ❌ NOT COVERED | Not applicable: non-containerized web app |
| charter.md | Non-containerized web apps default to App Service; Windows only if dependency remains | ✅ COVERED | 001, 003, 007 |
| charter.md | OS-level dependencies use App Service Managed Instance unless containerizable | ❌ NOT COVERED | No remaining OS-level dependency assumed; 001 and 003 remove identified dependencies |
| charter.md | Stateful monolith defaults to Container Apps with backing services, with App Service timeline override | ❌ NOT COVERED | More-specific MVC workload row applies |
| charter.md | EOL runtimes refactor to approved runtime on selected compute | ✅ COVERED | 001, 007 |
| charter.md | Background workers and scheduled jobs use Container Apps, AKS for complex orchestration | ❌ NOT COVERED | No separate worker identified |
| charter.md | Event-driven/messaging workloads use Container Apps and Service Bus, AKS for complex orchestration | ❌ NOT COVERED | No separate messaging service identified; 003 migrates the web app's queue |
| charter.md | Choose first matching workload row and escalate if no match | ✅ COVERED | 001, 007 |
| charter.md | Cloud-first PaaS and managed services | ✅ COVERED | 002–005, 007 |
| charter.md | Zero data loss, validation and rollback | ✅ COVERED | 002–004, 007 |
| charter.md | Reversible steps and sign-off for one-way doors | ✅ COVERED | 007 |
| charter.md | Least privilege, Managed Identity and RBAC | ✅ COVERED | 002–005, 007 |
| charter.md | All infrastructure as Bicep or Terraform | ✅ COVERED | 007 |
| charter.md | Structured logs, metrics and traces via Azure Monitor | ✅ COVERED | 005, 007 |
| charter.md | Small independent waves and resource-group isolation | ✅ COVERED | 007 |
| charter.md | Right-size nonproduction, enforce minimum SKUs and cost tags | ✅ COVERED | 007 |
| charter.md | Defender for Cloud, TLS 1.2+ and Entra ID | ✅ COVERED | 005–007 |
| targets.md | .NET 10 and ASP.NET Core replace .NET Framework/MVC 5 | ✅ COVERED | 001 |
| targets.md | Java 21 and Spring Boot 3.x | ❌ NOT COVERED | Not applicable: no Java app |
| targets.md | Container Apps for containerized stateless apps; AKS for complex orchestration | ❌ NOT COVERED | Not applicable: non-containerized target |
| targets.md | App Service for non-containerized web apps | ✅ COVERED | 007 |
| targets.md | App Service Managed Instance for remaining OS-level dependencies | ❌ NOT COVERED | No remaining OS-level dependency assumed |
| targets.md | MVC upgrade uses App Service Linux and zero-downtime cutover | ✅ COVERED | 001, 007 |
| targets.md | LocalDB/SQL Server to Azure SQL Database | ✅ COVERED | 002 |
| targets.md | PostgreSQL to PostgreSQL Flexible Server | ❌ NOT COVERED | No PostgreSQL source |
| targets.md | MySQL to MySQL Flexible Server | ❌ NOT COVERED | No MySQL source |
| targets.md | Oracle/other RDBMS evaluated case by case | ❌ NOT COVERED | No such source identified |
| targets.md | Document stores to Azure Cosmos DB | ❌ NOT COVERED | No document store identified |
| targets.md | Memcached, Redis or in-process cache to Azure Managed Redis | ❌ NOT COVERED | No application cache/session-store use identified |
| targets.md | Local disk/file uploads to Blob Storage | ✅ COVERED | 004 |
| targets.md | SMB/NFS mount semantics to Azure Files | ❌ NOT COVERED | No SMB/NFS mount identified |
| targets.md | MSMQ to Azure Service Bus queue | ✅ COVERED | 003 |
| targets.md | Webhooks/polling to Event Grid | ❌ NOT COVERED | No such source identified |
| targets.md | Kafka streaming to Event Hubs | ❌ NOT COVERED | No Kafka source |
| targets.md | Custom gateways to API Management | ❌ NOT COVERED | No custom gateway identified |
| targets.md | Replace .NET Track 1 Azure SDK with Track 2 | ✅ COVERED | 005 — prohibits Track 1 |
| targets.md | Replace Java Track 1 Azure SDK with Track 2 | ❌ NOT COVERED | No Java app |
| targets.md | .NET log4net/NLog to OpenTelemetry and Azure Monitor | ✅ COVERED | 005 |
| targets.md | Java logging to OpenTelemetry and Azure Monitor | ❌ NOT COVERED | No Java app |
| targets.md | Replace credential-based Azure access with DefaultAzureCredential | ✅ COVERED | 002, 005 |
| targets.md | .NET configuration to App Configuration and Key Vault | ✅ COVERED | 005 |
| targets.md | Java configuration to App Configuration and Key Vault | ❌ NOT COVERED | No Java app |
| targets.md | .NET DI uses platform container | ✅ COVERED | 001 |
| targets.md | .NET HTTP uses IHttpClientFactory and resilience | ✅ COVERED | 001 |
| policies.md | Resource naming pattern and environment values | ✅ COVERED | 007 |
| policies.md | Required tags on every resource | ✅ COVERED | 007 |
| policies.md | System-assigned Managed Identity, DefaultAzureCredential and RBAC for Azure/service-to-service access | ✅ COVERED | 002–005, 007 |
| policies.md | No committed credentials, embedded keys or passwords; CI/CD service-principal secret rotation | ✅ COVERED | 005, 007 |
| policies.md | Key Vault secrets and RBAC, no access policies or secrets in source/config/env vars | ✅ COVERED | 005, 007 |
| policies.md | Disable storage shared-key access and public Blob containers | ✅ COVERED | 004, 007 |
| policies.md | HTTPS and TLS 1.2+; disable FTP/FTPS | ✅ COVERED | 007 |
| policies.md | No SQL password, storage AccountKey or Service Bus SharedAccessKey | ✅ COVERED | 002–004, 007 |
| policies.md | Production private endpoints for SQL, Storage, Key Vault and Service Bus | ✅ COVERED | 007 |
| policies.md | NSGs on every subnet; no public workload IP; approved ingress | ✅ COVERED | 007 |
| policies.md | Platform-managed encryption by default; CMK for confidential data | ✅ COVERED | 006–007 |
| policies.md | WAF and CIS Azure Foundations baseline | ✅ COVERED | 006–007 |
| policies.md | Preserve declared PCI-DSS, HIPAA or APRA CPS 234 scope only | ✅ COVERED | 006–007 |
| policies.md | Classify data; confidential data requires CMK, audit and restricted access | ✅ COVERED | 006–007 |
| policies.md | Approved Australian regions only; no cross-region replication without override | ✅ COVERED | 007 |
| policies.md | Central Log Analytics, data-plane diagnostics, 90-day online and one-year archive | ✅ COVERED | 005, 007 |
| policies.md | Prohibit .NET below 10, Framework, MVC 5 and System.Web | ✅ COVERED | 001 |
| policies.md | Prohibit deployed LocalDB and MSMQ/System.Messaging | ✅ COVERED | 002–003 |
| policies.md | Prohibit FTP/FTPS, basic authentication and key-based credentials | ✅ COVERED | 005, 007 |
| policies.md | Prohibit legacy Microsoft.Azure.* Track 1 SDKs | ✅ COVERED | 005 |
| policies.md | Prohibit App Service Free/Shared/Basic | ✅ COVERED | 007 |
| policies.md | Prohibit new SQL Basic/DTU and Service Bus Basic | ✅ COVERED | 007 |
| policies.md | Prohibit shared App Configuration Free and retired Log Analytics tiers | ✅ COVERED | 007 |
| policies.md | Prohibit production self-signed certificates | ✅ COVERED | 007 |
| policies.md | Prohibit Java below 21 and log4j 1.x | ❌ NOT COVERED | No Java app |
| policies.md | No hardcoded secrets or password/key connection strings | ✅ COVERED | 002–005, 007 |
| policies.md | No portal-only resources | ✅ COVERED | 007 |
| policies.md | Do not log secrets or personal data | ✅ COVERED | 005 |
| policies.md | No SELECT * | ✅ COVERED | 001 |
| policies.md | /health and /ready endpoints | ✅ COVERED | 001 |
| policies.md | OpenTelemetry logs, metrics and traces to Azure Monitor | ✅ COVERED | 005, 007 |
| policies.md | Graceful SIGTERM/cancellation shutdown | ✅ COVERED | 001, 005 |
| policies.md | Retry external and Azure calls with exponential backoff and jitter | ✅ COVERED | 001–005 |
| policies.md | IaC, zero-downtime cutover and central diagnostic logging | ✅ COVERED | 007 |
| policies.md | App Service minimum S1 nonproduction and P0v3 production | ✅ COVERED | 007 |
| policies.md | SQL General Purpose, serverless allowed nonproduction, provisioned production | ✅ COVERED | 007 |
| policies.md | Managed Redis B0 nonproduction and B1 production | ❌ NOT COVERED | No Redis target selected |
| policies.md | Service Bus Standard minimum | ✅ COVERED | 007 |
| policies.md | StorageV2 approved redundancy tiers | ✅ COVERED | 007 |
| policies.md | Key Vault Standard; Premium for HSM | ✅ COVERED | 007 |
| policies.md | App Configuration Standard | ✅ COVERED | 007 |
| policies.md | Log Analytics PerGB2018 | ✅ COVERED | 007 |
| policies.md | Build and unit/integration test after each code change | ✅ COVERED | 001–006 |
| policies.md | Validate Bicep/Terraform templates before deployment | ✅ COVERED | 007 |
| policies.md | Staging-slot/preview smoke tests before cutover | ✅ COVERED | 007 |
| policies.md | Dependency scanning; container scanning only for container targets | ✅ COVERED | 006–007 |
| policies.md | Release gates, approval and minimum 80% coverage | ✅ COVERED | 007 |
| policies.md | No High or Critical dependency findings before production | ✅ COVERED | 006–007 |
| policies.md | .editorconfig, descriptive names, async, 120-character soft limit, 4 spaces and LF | ✅ COVERED | 001 |
| policies.md | No sync-over-async; use platform DI/IHttpClientFactory | ✅ COVERED | 001 |
| policies.md | No Thread.Sleep in async paths or swallowed catch-all exceptions | ✅ COVERED | 001 |
| policies.md | Java reactive I/O and exception rules | ❌ NOT COVERED | No Java app |

**COVERED: 80/103  ·  VIOLATED: 0/103  ·  NOT COVERED: 23/103**
