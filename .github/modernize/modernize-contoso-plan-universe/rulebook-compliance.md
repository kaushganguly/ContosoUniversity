## Rulebook Compliance

Rules are grouped only where they share the same applicability and task
coverage. NOT COVERED means the plan neither addresses nor conflicts with the
rule; it does not indicate a violation.

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | In-scope .NET web application; no excluded workload requested | ✅ COVERED | 001, 007 |
| charter.md | Match the specific ASP.NET MVC 5/.NET Framework 4.8 workload row | ✅ COVERED | 001, 007 |
| charter.md | Use Refactor for this workload; do not select a generic legacy target | ✅ COVERED | 001, 007 |
| charter.md | Zero-downtime production cutover | ✅ COVERED | 007 |
| charter.md | 90-day execution cycle | ✅ COVERED | 007 |
| charter.md | Preserve identified compliance posture; do not invent a regime | ✅ COVERED | 007 |
| charter.md | Cloud-first Azure PaaS | ✅ COVERED | 002-007 |
| charter.md | Zero data loss and validated migration/rollback | ✅ COVERED | 002, 007 |
| charter.md | Reversible deployment and rollback | ✅ COVERED | 002, 007 |
| charter.md | Least privilege and managed identity | ✅ COVERED | 002-007 |
| charter.md | Infrastructure as code | ✅ COVERED | 007 |
| charter.md | Structured observability with metrics and traces | ✅ COVERED | 007 |
| charter.md | Prefer managed services | ✅ COVERED | 002-007 |
| charter.md | Isolate resources to minimize blast radius | ✅ COVERED | 007 |
| charter.md | Right-size resources and attribute cost | ✅ COVERED | 007 |
| charter.md | Security by design, TLS 1.2+, and Entra-based identity | ✅ COVERED | 002-007 |
| targets.md | .NET 10; MVC 5 migrates to ASP.NET Core | ✅ COVERED | 001 |
| targets.md | Java 21 LTS and Spring Boot 3.x | ❌ NOT COVERED | - |
| targets.md | ASP.NET MVC on .NET Framework 4.8 uses App Service on Linux | ✅ COVERED | 001, 007 |
| targets.md | Containerized stateless apps use Container Apps | ❌ NOT COVERED | - |
| targets.md | Complex orchestration uses AKS | ❌ NOT COVERED | - |
| targets.md | Non-containerized web apps use App Service | ✅ COVERED | 007 |
| targets.md | Remaining OS-level dependencies use App Service Managed Instance | ❌ NOT COVERED | - |
| targets.md | Stateful monolith target and decomposition override | ❌ NOT COVERED | - |
| targets.md | Generic legacy framework target | ✅ COVERED | 001, 007 |
| targets.md | Background worker target | ❌ NOT COVERED | - |
| targets.md | Event-driven/messaging compute target | ❌ NOT COVERED | - |
| targets.md | SQL Server LocalDB to Azure SQL Database | ✅ COVERED | 002 |
| targets.md | PostgreSQL to Azure Database for PostgreSQL | ❌ NOT COVERED | - |
| targets.md | MySQL to Azure Database for MySQL | ❌ NOT COVERED | - |
| targets.md | Oracle/other RDBMS case-by-case evaluation | ❌ NOT COVERED | - |
| targets.md | MongoDB/DynamoDB/document stores to Cosmos DB | ❌ NOT COVERED | - |
| targets.md | In-process/self-hosted cache to Azure Cache for Redis | ❌ NOT COVERED | - |
| targets.md | Local upload storage to Azure Blob Storage | ✅ COVERED | 004 |
| targets.md | SMB file shares to Azure Files when mount semantics apply | ❌ NOT COVERED | - |
| targets.md | MSMQ to Azure Service Bus queue | ✅ COVERED | 003 |
| targets.md | Custom webhooks/polling to Event Grid | ❌ NOT COVERED | - |
| targets.md | Kafka to Event Hubs | ❌ NOT COVERED | - |
| targets.md | Legacy API gateway to API Management | ❌ NOT COVERED | - |
| targets.md | Track 1 Azure SDK to Track 2 | ❌ NOT COVERED | - |
| targets.md | Logging migrations to OpenTelemetry and Azure Monitor | ✅ COVERED | 007 |
| targets.md | Connection strings/hardcoded keys to managed identity | ✅ COVERED | 002-007 |
| targets.md | .NET Web.config settings/secrets to App Configuration/Key Vault | ✅ COVERED | 005 |
| targets.md | Java configuration migration | ❌ NOT COVERED | - |
| targets.md | Legacy DI container to built-in .NET DI | ❌ NOT COVERED | - |
| targets.md | Raw HttpClient/WebClient/RestSharp to IHttpClientFactory | ❌ NOT COVERED | - |
| policies.md | CAF resource naming and required resource tags | ✅ COVERED | 007 |
| policies.md | System-assigned managed identity and Azure RBAC | ✅ COVERED | 002-007 |
| policies.md | Key Vault for secrets; no committed/configured secrets | ✅ COVERED | 005-007 |
| policies.md | HTTPS/TLS, disabled FTP, private data endpoints, NSGs, no public workload IPs | ✅ COVERED | 007 |
| policies.md | Platform encryption; CMK for confidential data | ✅ COVERED | 007 |
| policies.md | WAF and CIS Azure Foundations Benchmark | ✅ COVERED | 007 |
| policies.md | Preserve known regulatory scope; do not invent one | ✅ COVERED | 007 |
| policies.md | Student personal data classified confidential; audit and restricted access | ✅ COVERED | 007 |
| policies.md | Approved regions and no cross-region replication | ✅ COVERED | 007 |
| policies.md | Central Log Analytics, data-plane diagnostics, retention | ✅ COVERED | 007 |
| policies.md | Prohibit .NET Framework, MVC 5/System.Web, LocalDB, and MSMQ | ✅ COVERED | 001-004 |
| policies.md | Prohibit FTP, basic auth, legacy Azure SDKs, and production self-signed certificates | ✅ COVERED | 007 |
| policies.md | Prohibit unsupported App Service, SQL, Service Bus, App Configuration, and Log Analytics SKUs | ✅ COVERED | 002-007 |
| policies.md | Prohibit Java below 21 and log4j 1.x | ❌ NOT COVERED | - |
| policies.md | No hardcoded credentials or embedded-key connection strings | ✅ COVERED | 002, 003, 005-007 |
| policies.md | No portal-only resources | ✅ COVERED | 007 |
| policies.md | Do not log secrets or personal data | ✅ COVERED | 003, 007 |
| policies.md | Avoid SELECT * | ✅ COVERED | 002 |
| policies.md | Generated services include /health and /ready | ✅ COVERED | 007 |
| policies.md | Generated services emit OpenTelemetry telemetry to Azure Monitor | ✅ COVERED | 007 |
| policies.md | Generated services shut down gracefully | ✅ COVERED | 007 |
| policies.md | External calls retry with exponential backoff and jitter | ✅ COVERED | 007 |
| policies.md | All infrastructure via Bicep/Terraform | ✅ COVERED | 007 |
| policies.md | Production cutover uses a zero-downtime mechanism | ✅ COVERED | 007 |
| policies.md | Diagnostic logs sent to Log Analytics | ✅ COVERED | 007 |
| policies.md | App Service plan Standard S1 or Premium v3+ | ✅ COVERED | 007 |
| policies.md | Azure SQL Database General Purpose | ✅ COVERED | 002, 007 |
| policies.md | Service Bus Standard or Premium | ✅ COVERED | 003, 007 |
| policies.md | StorageV2 with approved environment-specific SKU | ✅ COVERED | 004, 007 |
| policies.md | Key Vault Standard; Premium only for HSM keys | ✅ COVERED | 005, 007 |
| policies.md | App Configuration Standard | ✅ COVERED | 005, 007 |
| policies.md | Log Analytics PerGB2018 | ✅ COVERED | 007 |
| policies.md | Deploy only to eastus, eastus2, or westus2 | ✅ COVERED | 007 |
| policies.md | Build and test after code changes | ✅ COVERED | 001-006 |
| policies.md | Dependency scan; container scan only for container targets | ✅ COVERED | 006, 007 |
| policies.md | Pipeline gates: build, tests, analysis, scans, staging, smoke, approval | ✅ COVERED | 006, 007 |
| policies.md | Minimum 80% code coverage | ✅ COVERED | 007 |
| policies.md | No High or Critical dependency findings before production | ✅ COVERED | 006 |
| policies.md | .editorconfig, descriptive names, async patterns, formatting, line limit | ✅ COVERED | 001 |
| policies.md | Avoid sync-over-async | ✅ COVERED | 001 |
| policies.md | Use IHttpClientFactory instead of new HttpClient | ❌ NOT COVERED | - |
| policies.md | Use Task.Delay instead of Thread.Sleep in async paths | ✅ COVERED | 001 |
| policies.md | Do not swallow catch-all exceptions | ✅ COVERED | 001, 003 |
| policies.md | Java reactive I/O and exception-handling guidance | ❌ NOT COVERED | - |

**COVERED: 67/90 · VIOLATED: 0/90 · NOT COVERED: 23/90**
