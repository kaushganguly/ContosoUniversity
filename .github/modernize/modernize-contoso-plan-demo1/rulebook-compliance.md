## Rulebook Compliance

This is a plan-level assessment, not evidence that the migration has been
implemented. Rules for absent source technologies or unselected architectures
are marked NOT COVERED; conditional regulatory controls are covered when
applicable. Task numbers refer to the internal task list.

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | Scope: .NET web apps and custom libraries; exclude out-of-scope workloads | ✅ COVERED | 001–008 |
| charter.md | Apply rules where their preconditions match | ✅ COVERED | 007–008 |
| charter.md | Zero-downtime production cutover | ✅ COVERED | 008 |
| charter.md | Target 90-day waves | ✅ COVERED | 008 |
| charter.md | Preserve declared PCI-DSS, HIPAA or APRA CPS 234 controls | ✅ COVERED | 007 |
| charter.md | MVC 5/.NET Framework 4.8: refactor to .NET 10 on Linux App Service | ✅ COVERED | 001, 008 |
| charter.md | Containerized stateless apps: Container Apps; AKS override | ❌ NOT COVERED | - |
| charter.md | Non-containerized web apps: App Service | ✅ COVERED | 008 |
| charter.md | OS-level dependencies: Managed Instance or container override | ❌ NOT COVERED | - |
| charter.md | Stateful monoliths: Container Apps or App Service override | ❌ NOT COVERED | - |
| charter.md | EOL runtime: refactor to approved runtime | ✅ COVERED | 001 |
| charter.md | Background workers: Container Apps or AKS override | ❌ NOT COVERED | - |
| charter.md | Event-driven messaging: Container Apps and Service Bus; AKS override | ❌ NOT COVERED | - |
| charter.md | First matching workload row takes precedence over generic legacy row | ✅ COVERED | 001, 008 |
| charter.md | Azure PaaS and managed services first | ✅ COVERED | 002–005, 008 |
| charter.md | Validated data migration and rollback before cutover | ✅ COVERED | 002, 004, 008 |
| charter.md | Reversible steps; sign-off for irreversible changes | ✅ COVERED | 008 |
| charter.md | Managed identity and least-privilege RBAC | ✅ COVERED | 002–005, 008 |
| charter.md | Infrastructure as code | ✅ COVERED | 008 |
| charter.md | Structured logs, metrics and traces through Azure Monitor | ✅ COVERED | 006 |
| charter.md | Minimize blast radius through isolated waves | ✅ COVERED | 008 |
| charter.md | Right-size non-production, enforce minimum SKUs and cost tags | ✅ COVERED | 002–006, 008 |
| charter.md | Defender for Cloud, TLS 1.2+ and Entra ID | ✅ COVERED | 001, 007–008 |
| targets.md | .NET 10 and ASP.NET Core for MVC 5 | ✅ COVERED | 001 |
| targets.md | Java 21 LTS and Spring Boot 3.x | ❌ NOT COVERED | - |
| targets.md | Containerized stateless apps: Azure Container Apps | ❌ NOT COVERED | - |
| targets.md | Complex orchestration: AKS | ❌ NOT COVERED | - |
| targets.md | Non-containerized web apps: App Service | ✅ COVERED | 008 |
| targets.md | OS-level dependencies: App Service Managed Instance | ❌ NOT COVERED | - |
| targets.md | Upgraded ASP.NET Core: Linux App Service and zero-downtime cutover | ✅ COVERED | 001, 008 |
| targets.md | SQL Server/LocalDB: Azure SQL Database | ✅ COVERED | 002 |
| targets.md | PostgreSQL: Azure Database for PostgreSQL Flexible Server | ❌ NOT COVERED | - |
| targets.md | MySQL: Azure Database for MySQL Flexible Server | ❌ NOT COVERED | - |
| targets.md | Oracle/other RDBMS: case-by-case evaluation | ❌ NOT COVERED | - |
| targets.md | MongoDB/DynamoDB/document stores: Cosmos DB | ❌ NOT COVERED | - |
| targets.md | Memcached, Redis and in-process caches: Azure Managed Redis | ❌ NOT COVERED | - |
| targets.md | Local files and uploads: Azure Blob Storage | ✅ COVERED | 004 |
| targets.md | SMB/NFS shares: Azure Files when mount semantics required | ❌ NOT COVERED | - |
| targets.md | MSMQ and enterprise queues: Azure Service Bus queue | ✅ COVERED | 003 |
| targets.md | Webhooks/polling: Event Grid | ❌ NOT COVERED | - |
| targets.md | Kafka streaming: Event Hubs | ❌ NOT COVERED | - |
| targets.md | Legacy gateways: API Management | ❌ NOT COVERED | - |
| targets.md | .NET Azure Track 1 SDKs: Track 2 | ✅ COVERED | 007 |
| targets.md | Java Azure Track 1 SDKs: Track 2 | ❌ NOT COVERED | - |
| targets.md | .NET log4net/NLog: OpenTelemetry and Azure Monitor | ✅ COVERED | 006 |
| targets.md | Java logging: OpenTelemetry and Azure Monitor | ❌ NOT COVERED | - |
| targets.md | Connection strings/hardcoded keys: DefaultAzureCredential | ✅ COVERED | 002–005 |
| targets.md | .NET configuration: App Configuration and Key Vault | ✅ COVERED | 005 |
| targets.md | Java configuration: App Configuration and Key Vault | ❌ NOT COVERED | - |
| targets.md | .NET DI: built-in container | ✅ COVERED | 001 |
| targets.md | .NET HTTP: IHttpClientFactory with resilience | ✅ COVERED | 001 |
| policies.md | Resource naming pattern and required tags | ✅ COVERED | 008 |
| policies.md | System-assigned managed identity, DefaultAzureCredential and RBAC | ✅ COVERED | 002–005, 008 |
| policies.md | No committed credentials or key-bearing connection strings | ✅ COVERED | 002–005, 007 |
| policies.md | Service principal secrets: CI/CD only, rotate every 90 days | ✅ COVERED | 007 |
| policies.md | Key Vault secrets, RBAC and disabled access policies | ✅ COVERED | 005 |
| policies.md | No secrets in config files or environment variables | ✅ COVERED | 005 |
| policies.md | Disable storage shared keys and public Blob containers | ✅ COVERED | 004 |
| policies.md | HTTPS and TLS 1.2+; prohibit TLS 1.0/1.1 | ✅ COVERED | 007–008 |
| policies.md | Disable FTP and FTPS | ✅ COVERED | 008 |
| policies.md | No SQL password, storage AccountKey or Service Bus SharedAccessKey | ✅ COVERED | 002–004, 007 |
| policies.md | Production private endpoints for SQL, Storage, Key Vault and Service Bus | ✅ COVERED | 002–005, 008 |
| policies.md | NSGs on every subnet and no public workload IPs; approved ingress | ✅ COVERED | 008 |
| policies.md | Platform-managed encryption; confidential data uses Key Vault CMK | ✅ COVERED | 007 |
| policies.md | WAF and CIS Azure Foundations Benchmark | ✅ COVERED | 007 |
| policies.md | Regulatory scope applied only when declared | ✅ COVERED | 007 |
| policies.md | Confidential data: CMK, audit and restricted access | ✅ COVERED | 007 |
| policies.md | Approved regions and no cross-region replication without override | ✅ COVERED | 008 |
| policies.md | Data-plane diagnostics to central Log Analytics; retention and archive | ✅ COVERED | 006 |
| policies.md | Prohibit .NET below 10, Framework, MVC 5 and System.Web | ✅ COVERED | 001 |
| policies.md | Prohibit LocalDB, MSMQ and System.Messaging at runtime | ✅ COVERED | 002–003 |
| policies.md | Prohibit FTP/FTPS and basic authentication | ✅ COVERED | 007–008 |
| policies.md | Prohibit hardcoded credentials and key-based connection strings | ✅ COVERED | 002–005, 007 |
| policies.md | Prohibit legacy Microsoft.Azure Track 1 SDKs | ✅ COVERED | 007 |
| policies.md | Prohibit App Service Free, Shared and Basic | ✅ COVERED | 008 |
| policies.md | Prohibit Azure SQL Basic and DTU tiers | ✅ COVERED | 002 |
| policies.md | Prohibit Service Bus Basic | ✅ COVERED | 003 |
| policies.md | Prohibit App Configuration Free for shared environments | ✅ COVERED | 005 |
| policies.md | Prohibit retired Log Analytics tiers | ✅ COVERED | 006 |
| policies.md | Prohibit production self-signed certificates | ✅ COVERED | 007 |
| policies.md | Prohibit Java below 21 and log4j 1.x | ❌ NOT COVERED | - |
| policies.md | Prohibit portal-only resources | ✅ COVERED | 008 |
| policies.md | Prohibit logging secrets or personal data | ✅ COVERED | 006–007 |
| policies.md | Prohibit SELECT * | ✅ COVERED | 001 |
| policies.md | Provide /health and /ready | ✅ COVERED | 001 |
| policies.md | OpenTelemetry logs, metrics and traces to Azure Monitor | ✅ COVERED | 006 |
| policies.md | Graceful shutdown | ✅ COVERED | 001 |
| policies.md | External calls: exponential backoff and jitter | ✅ COVERED | 001–006 |
| policies.md | Bicep or Terraform for all infrastructure | ✅ COVERED | 008 |
| policies.md | Production cutover via slot, blue-green or canary | ✅ COVERED | 008 |
| policies.md | App Service S1 non-production, P0v3+ production | ✅ COVERED | 008 |
| policies.md | SQL General Purpose; production provisioned | ✅ COVERED | 002 |
| policies.md | Managed Redis Balanced B0/B1+ | ❌ NOT COVERED | - |
| policies.md | Service Bus Standard or Premium | ✅ COVERED | 003 |
| policies.md | StorageV2 approved redundancy tiers | ✅ COVERED | 004 |
| policies.md | Key Vault Standard; Premium when HSM required | ✅ COVERED | 005 |
| policies.md | App Configuration Standard | ✅ COVERED | 005 |
| policies.md | Log Analytics PerGB2018 | ✅ COVERED | 006 |
| policies.md | Deploy only in australiaeast or australiasoutheast | ✅ COVERED | 008 |
| policies.md | Build and run unit/integration tests after every code change | ✅ COVERED | 001, 007 |
| policies.md | Validate IaC templates before deployment | ✅ COVERED | 008 |
| policies.md | Smoke-test staging slot before cutover | ✅ COVERED | 008 |
| policies.md | Dependency scan; container scan only for container targets | ✅ COVERED | 007–008 |
| policies.md | Pipeline gates, production approval and 80% coverage | ✅ COVERED | 007–008 |
| policies.md | No High or Critical dependency findings before production | ✅ COVERED | 007 |
| policies.md | .editorconfig, naming, async style, indentation and line endings | ✅ COVERED | 001 |
| policies.md | .NET: avoid sync-over-async and Thread.Sleep in async paths | ✅ COVERED | 001 |
| policies.md | .NET: platform DI and IHttpClientFactory | ✅ COVERED | 001 |
| policies.md | .NET: no swallowed catch-all exceptions | ✅ COVERED | 001 |
| policies.md | Java reactive I/O and catch-all exception guidance | ❌ NOT COVERED | - |

**COVERED: 86/110  ·  VIOLATED: 0/110  ·  NOT COVERED: 24/110**
