## Rulebook Compliance

The statuses below reflect coverage in this plan and its tasks. “NOT COVERED”
identifies an unaddressed or unverified requirement; it does not assert that
the application currently violates that requirement. Several infrastructure
and pipeline controls require scope or environment decisions not supplied by
the request.

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | Scope: modernize the in-scope web application | ✅ COVERED | 001–007 |
| charter.md | Production migration uses zero-downtime blue-green/canary | ✅ COVERED | 003, 007 |
| charter.md | Target 90-day execution cycles per wave | ❌ NOT COVERED | - |
| charter.md | Regulated applications preserve compliance posture | ❌ NOT COVERED | - |
| charter.md | Use Rehost, Replatform, or Refactor for app modernization | ✅ COVERED | 001–007 |
| charter.md | Select compute using the workload profile and decision sequence | ✅ COVERED | 007 |
| charter.md | Non-containerized stateless web app targets App Service | ✅ COVERED | 007 |
| charter.md | Containerized stateless web app targets Container Apps | ❌ NOT COVERED | - |
| charter.md | Complex orchestration targets AKS | ❌ NOT COVERED | - |
| charter.md | OS-level dependencies target App Service Managed Instance | ❌ NOT COVERED | - |
| charter.md | Stateful monolith target and decomposition override | ❌ NOT COVERED | - |
| charter.md | Legacy EOL framework targets Container Apps or App Service MI | ❌ NOT COVERED | - |
| charter.md | Background workers target Container Apps | ❌ NOT COVERED | - |
| charter.md | Event-driven/messaging workloads use Container Apps and Service Bus | ❌ NOT COVERED | - |
| charter.md | Cloud-first: prefer Azure PaaS; IaaS only when required | ✅ COVERED | 003, 004, 007 |
| charter.md | Zero data loss: validate migration and rollback before cutover | ✅ COVERED | 003, 007 |
| charter.md | Reversibility: avoid one-way changes without sign-off | ✅ COVERED | 003, 007 |
| charter.md | Least privilege: Azure RBAC, managed identity, no shared credentials | ❌ NOT COVERED | 003, 004, 007 |
| charter.md | Infrastructure as code; no portal-only resources | ❌ NOT COVERED | - |
| charter.md | Azure Monitor observability: structured logs, metrics, and traces | ✅ COVERED | 001, 007 |
| charter.md | Prefer managed databases, caches, and brokers | ✅ COVERED | 003, 004 |
| charter.md | Minimize blast radius with small waves and resource-group isolation | ❌ NOT COVERED | - |
| charter.md | Right-size, prefer consumption SKUs, and tag for cost attribution | ❌ NOT COVERED | - |
| charter.md | Defender for Cloud, TLS 1.2+, and Entra ID authentication | ❌ NOT COVERED | 003, 004, 007 |
| policies.md | Resource naming follows `{env}-{app}-{service}-{resourcetype}` | ❌ NOT COVERED | - |
| policies.md | Every resource has the five required environment/owner/cost/workload/wave tags | ❌ NOT COVERED | - |
| policies.md | Service-to-service authentication uses Managed Identity / DefaultAzureCredential | ✅ COVERED | 003, 004, 007 |
| policies.md | Key Vault stores secrets; use RBAC, not access policies | ❌ NOT COVERED | - |
| policies.md | Data services use private endpoints; NSGs protect subnets; workloads have no public IP | ❌ NOT COVERED | 003, 004 |
| policies.md | TLS 1.2+ is enforced and TLS 1.0/1.1 is prohibited | ✅ COVERED | 003, 004, 007 |
| policies.md | At-rest encryption uses platform keys by default; CMK for confidential/regulated data | ❌ NOT COVERED | - |
| policies.md | WAF and CIS Azure Foundations Benchmark baseline | ❌ NOT COVERED | - |
| policies.md | Classify PII/confidential data and apply CMK, audit, and access controls | ❌ NOT COVERED | - |
| policies.md | Use approved regions; no cross-region replication without override | ❌ NOT COVERED | - |
| policies.md | Diagnostic settings, central Log Analytics, and specified retention | ❌ NOT COVERED | - |
| policies.md | Prohibit FTP/FTPS, basic auth, self-signed production certificates, and Track 1 Azure SDKs | ❌ NOT COVERED | - |
| policies.md | Prohibit Java below 11 and log4j 1.x | ❌ NOT COVERED | - |
| policies.md | Prohibit .NET Framework versions below 4.8 | ✅ COVERED | 001 |
| policies.md | No hardcoded secrets or embedded connection keys | ✅ COVERED | 003, 004, 007 |
| policies.md | Do not use `SELECT *` | ❌ NOT COVERED | - |
| policies.md | Provide `/health` liveness and `/ready` readiness endpoints | ✅ COVERED | 001, 007 |
| policies.md | Use OpenTelemetry or Azure Monitor structured logging | ✅ COVERED | 001, 007 |
| policies.md | Support graceful shutdown and cancellation | ✅ COVERED | 001, 007 |
| policies.md | External calls use exponential backoff with jitter | ✅ COVERED | 001, 007 |
| policies.md | Use an approved Azure region | ❌ NOT COVERED | - |
| policies.md | Scan dependencies and container images with approved scanners | ❌ NOT COVERED | 006 |
| policies.md | Gate pipeline on build, tests, code analysis, scans, staging/smoke tests, and production approval | ❌ NOT COVERED | 006, 007 |
| policies.md | Maintain at least 80% code coverage | ❌ NOT COVERED | - |
| policies.md | No High or Critical dependency findings before production | ❌ NOT COVERED | 006 |
| policies.md | Require `.editorconfig`, descriptive names, async patterns, line limit, and LF/4-space formatting | ❌ NOT COVERED | - |
| policies.md | Avoid sync-over-async in .NET | ❌ NOT COVERED | - |
| policies.md | Use `IHttpClientFactory` rather than `new HttpClient()` | ❌ NOT COVERED | - |
| policies.md | Use `Task.Delay` rather than `Thread.Sleep` in async paths | ❌ NOT COVERED | - |
| policies.md | Do not swallow errors in catch-all `catch(Exception)` handlers | ❌ NOT COVERED | - |
| policies.md | Avoid catch-all exception handling that swallows errors in Java | ❌ NOT COVERED | - |
| targets.md | Target .NET 8+ LTS | ✅ COVERED | 001 |
| targets.md | Upgrade EOL .NET Framework 4.x, .NET Core 3.1, and .NET 6 applications | ✅ COVERED | 001 |
| targets.md | Containerized stateless workloads use Azure Container Apps | ❌ NOT COVERED | - |
| targets.md | Complex orchestration/multi-container workloads use AKS | ❌ NOT COVERED | - |
| targets.md | Non-containerized web apps use Azure App Service | ✅ COVERED | 007 |
| targets.md | Apps with OS-level dependencies use App Service Managed Instance | ❌ NOT COVERED | - |
| targets.md | SQL Server uses Azure SQL Database by default | ✅ COVERED | 003 |
| targets.md | PostgreSQL uses Azure Database for PostgreSQL Flexible Server | ❌ NOT COVERED | - |
| targets.md | MySQL uses Azure Database for MySQL Flexible Server | ❌ NOT COVERED | - |
| targets.md | Oracle/other RDBMS require case-by-case Azure SQL/PostgreSQL evaluation | ❌ NOT COVERED | - |
| targets.md | Document stores use Azure Cosmos DB with an appropriate API | ❌ NOT COVERED | - |
| targets.md | Distributed cache/session state uses Azure Cache for Redis | ❌ NOT COVERED | - |
| targets.md | Unstructured file storage uses Azure Blob Storage | ❌ NOT COVERED | - |
| targets.md | SMB/NFS mount requirements use Azure Files | ❌ NOT COVERED | - |
| targets.md | MSMQ and other listed enterprise queues use Azure Service Bus | ✅ COVERED | 004 |
| targets.md | Custom webhooks/polling use Azure Event Grid when event-driven | ❌ NOT COVERED | - |
| targets.md | Kafka/high-throughput streaming use Azure Event Hubs | ❌ NOT COVERED | - |
| targets.md | Legacy gateways/reverse proxies use Azure API Management | ❌ NOT COVERED | - |
| targets.md | Azure SDK Track 1 packages migrate to Track 2 | ❌ NOT COVERED | - |
| targets.md | .NET log4net/NLog migrates to OpenTelemetry and Azure Monitor | ❌ NOT COVERED | - |
| targets.md | Java logging migrates to OpenTelemetry and Azure Monitor | ❌ NOT COVERED | - |
| targets.md | Connection strings/hardcoded keys migrate to DefaultAzureCredential | ✅ COVERED | 003, 004, 007 |
| targets.md | .NET web.config/app.config settings move to App Configuration and Key Vault | ❌ NOT COVERED | - |
| targets.md | Java configuration moves to App Configuration and Key Vault | ❌ NOT COVERED | - |
| targets.md | Autofac/Unity/Ninject migrates to built-in .NET dependency injection | ❌ NOT COVERED | - |
| targets.md | Raw HttpClient/WebClient/RestSharp uses IHttpClientFactory with resilience | ❌ NOT COVERED | - |

**COVERED: 24/81  ·  NOT COVERED: 57/81**
