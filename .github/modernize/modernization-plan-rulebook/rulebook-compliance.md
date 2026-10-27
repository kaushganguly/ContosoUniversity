## Rulebook Compliance

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | In-scope .NET web application; modernization scope excludes unrelated workloads | ✅ COVERED | 001, 005 |
| charter.md | Production migration requires zero downtime | ✅ COVERED | 005 |
| charter.md | Target execution cycle is 90 days per wave | ❌ NOT COVERED | - |
| charter.md | Regulated applications preserve their compliance posture | ❌ NOT COVERED | - |
| charter.md | Supported 6R strategies are Rehost, Replatform, and Refactor | ✅ COVERED | 001, 002, 003, 005 |
| charter.md | Stateless non-containerized web apps use App Service | ✅ COVERED | 005 |
| charter.md | Containerized stateless apps use Container Apps; complex orchestration uses AKS | ❌ NOT COVERED | - |
| charter.md | OS-dependent apps use App Service Managed Instance unless containerized | ❌ NOT COVERED | - |
| charter.md | Stateful monoliths are refactored with backing services or App Service | ✅ COVERED | 001, 002, 003, 005 |
| charter.md | EOL applications are refactored to a supported runtime; OS dependencies use Managed Instance | ✅ COVERED | 001 |
| charter.md | Background workers use Container Apps; complex orchestration uses AKS | ❌ NOT COVERED | - |
| charter.md | Event-driven/messaging workloads use Container Apps and Service Bus | ✅ COVERED | 003, 005 |
| charter.md | Apply the workload decision sequence and escalate unmatched profiles | ✅ COVERED | 005 |
| charter.md | Cloud-first Azure PaaS; IaaS only when required | ✅ COVERED | 002, 003, 005 |
| charter.md | Zero data loss and validated migration/rollback before cutover | ✅ COVERED | 002 |
| charter.md | Reversible steps; sign-off for one-way changes | ✅ COVERED | 002 |
| charter.md | Least privilege with Azure RBAC and managed identities | ✅ COVERED | 002, 003, 005 |
| charter.md | Infrastructure managed through Bicep or Terraform, not portal-only | ✅ COVERED | 005 |
| charter.md | Structured logs, metrics, and traces through Azure Monitor | ✅ COVERED | 001, 005 |
| charter.md | Prefer managed databases, caches, and brokers | ✅ COVERED | 002, 003 |
| charter.md | Minimize blast radius with independent waves and resource-group isolation | ✅ COVERED | 005 |
| charter.md | Right-size resources, prefer consumption SKUs, and tag costs | ✅ COVERED | 005 |
| charter.md | Security by design: Defender for Cloud, TLS 1.2+, and Entra ID | ✅ COVERED | 002, 003, 004, 005 |
| targets.md | Use supported .NET 8+ LTS; upgrade EOL .NET Framework 4.x | ✅ COVERED | 001 |
| targets.md | Non-containerized web applications target App Service | ✅ COVERED | 005 |
| targets.md | Containerized stateless applications target Container Apps | ❌ NOT COVERED | - |
| targets.md | Complex orchestration targets AKS | ❌ NOT COVERED | - |
| targets.md | OS-level dependencies target App Service Managed Instance | ❌ NOT COVERED | - |
| targets.md | Select workload target by profile; no universal default | ✅ COVERED | 005 |
| targets.md | SQL Server targets Azure SQL Database by default | ✅ COVERED | 002 |
| targets.md | PostgreSQL targets Azure Database for PostgreSQL Flexible Server | ❌ NOT COVERED | - |
| targets.md | MySQL targets Azure Database for MySQL Flexible Server | ❌ NOT COVERED | - |
| targets.md | Oracle/other RDBMS evaluated case-by-case | ❌ NOT COVERED | - |
| targets.md | MongoDB/DynamoDB/document stores target Azure Cosmos DB | ❌ NOT COVERED | - |
| targets.md | Memcached/self-hosted/in-process caches target Azure Cache for Redis | ❌ NOT COVERED | - |
| targets.md | File shares, NFS, and local disk target Azure Blob Storage | ❌ NOT COVERED | - |
| targets.md | SMB/NFS mount semantics target Azure Files | ❌ NOT COVERED | - |
| targets.md | RabbitMQ/MSMQ/ActiveMQ/IBM MQ target Azure Service Bus | ✅ COVERED | 003 |
| targets.md | Webhooks/polling target Azure Event Grid | ❌ NOT COVERED | - |
| targets.md | Kafka/high-throughput streaming targets Azure Event Hubs | ❌ NOT COVERED | - |
| targets.md | Custom proxies/gateways target Azure API Management | ❌ NOT COVERED | - |
| targets.md | .NET Azure SDK Track 1 migrates to Track 2 when present | ❌ NOT COVERED | - |
| targets.md | Java Azure SDK migrates to `com.azure:*` | ❌ NOT COVERED | - |
| targets.md | .NET log4net/NLog migrate to OpenTelemetry and Azure Monitor | ✅ COVERED | 001 |
| targets.md | Java logging migrates to OpenTelemetry and Azure Monitor | ❌ NOT COVERED | - |
| targets.md | Connection strings/hardcoded keys replaced by managed identity | ✅ COVERED | 002, 003, 005 |
| targets.md | .NET configuration externalized to Azure App Configuration and Key Vault | ✅ COVERED | 005 |
| targets.md | Java configuration externalized to Azure App Configuration and Key Vault | ❌ NOT COVERED | - |
| targets.md | .NET Autofac/Unity/Ninject migrated to built-in dependency injection, if present | ✅ COVERED | 001 |
| targets.md | .NET raw HttpClient/WebClient/RestSharp use IHttpClientFactory, if present | ✅ COVERED | 001 |
| policies.md | Resource names follow `{env}-{app}-{service}-{resourcetype}` | ✅ COVERED | 005 |
| policies.md | Resource naming uses approved environment, workload, component, and CAF segments | ✅ COVERED | 005 |
| policies.md | Every resource tagged with `environment` | ✅ COVERED | 005 |
| policies.md | Every resource tagged with `owner` | ✅ COVERED | 005 |
| policies.md | Every resource tagged with `cost-center` | ✅ COVERED | 005 |
| policies.md | Every resource tagged with `workload` | ✅ COVERED | 005 |
| policies.md | Every resource tagged with `migration-wave` | ✅ COVERED | 005 |
| policies.md | Service-to-service authentication uses Managed Identity/DefaultAzureCredential | ✅ COVERED | 002, 003, 005 |
| policies.md | Key Vault secrets use RBAC; no secrets in source/config/environment variables | ✅ COVERED | 002, 003, 005 |
| policies.md | Private endpoints for data services; NSGs on subnets; gateway-routed ingress | ✅ COVERED | 005 |
| policies.md | TLS 1.2+ required; TLS 1.0/1.1 prohibited | ✅ COVERED | 002, 003, 005 |
| policies.md | Platform-managed encryption at rest by default; CMK for confidential/regulated data | ❌ NOT COVERED | - |
| policies.md | WAF and CIS Azure Foundations Benchmark baseline | ✅ COVERED | 004 |
| policies.md | General data classification uses standard encryption | ✅ COVERED | 002, 004 |
| policies.md | Confidential data uses CMK, audit logging, and restricted access | ❌ NOT COVERED | - |
| policies.md | Use approved regions; no cross-region replication without override | ✅ COVERED | 005 |
| policies.md | Diagnostic settings, central Log Analytics, 90-day online and one-year archive | ✅ COVERED | 005 |
| policies.md | Prohibit FTP/FTPS | ❌ NOT COVERED | - |
| policies.md | Prohibit Basic authentication | ❌ NOT COVERED | - |
| policies.md | Prohibit self-signed production certificates | ❌ NOT COVERED | - |
| policies.md | Prohibit legacy Azure SDK Track 1 | ❌ NOT COVERED | - |
| policies.md | Prohibit .NET Framework versions below 4.8 | ✅ COVERED | 001 |
| policies.md | Prohibit Java versions below 11 | ❌ NOT COVERED | - |
| policies.md | Prohibit log4j 1.x | ❌ NOT COVERED | - |
| policies.md | Prohibit hardcoded secrets and credentials | ✅ COVERED | 002, 003, 005 |
| policies.md | Prohibit embedded connection keys | ✅ COVERED | 002, 003 |
| policies.md | Prohibit `SELECT *` | ✅ COVERED | 002 |
| policies.md | Provide `/health` liveness endpoint | ✅ COVERED | 001 |
| policies.md | Provide `/ready` readiness endpoint | ✅ COVERED | 001 |
| policies.md | Use OpenTelemetry or Azure Monitor structured logging | ✅ COVERED | 001, 005 |
| policies.md | Support graceful shutdown/cancellation | ✅ COVERED | 001, 003 |
| policies.md | Retry external calls with exponential backoff and jitter | ✅ COVERED | 001, 003 |
| policies.md | Deploy only to approved regions: eastus, eastus2, westus2, westeurope, northeurope | ✅ COVERED | 005 |
| policies.md | Scan container images with Trivy or equivalent | ❌ NOT COVERED | - |
| policies.md | Scan dependencies with Dependabot or equivalent | ✅ COVERED | 004 |
| policies.md | Pipeline build gate | ✅ COVERED | 001, 004 |
| policies.md | Pipeline unit-test gate | ✅ COVERED | 001, 004 |
| policies.md | Pipeline code-analysis gate | ✅ COVERED | 004 |
| policies.md | Pipeline dependency-scan gate | ✅ COVERED | 004 |
| policies.md | Pipeline container-scan gate | ❌ NOT COVERED | - |
| policies.md | Pipeline staging-deployment and smoke-test gates | ✅ COVERED | 005 |
| policies.md | Production deployment requires approval | ✅ COVERED | 005 |
| policies.md | Minimum 80% code coverage | ✅ COVERED | 004 |
| policies.md | No High or Critical dependency findings before production | ✅ COVERED | 004 |
| policies.md | `.editorconfig` required | ✅ COVERED | 001 |
| policies.md | Use descriptive names and avoid non-domain abbreviations | ✅ COVERED | 001 |
| policies.md | Prefer async/non-blocking patterns; 120-character soft line limit | ✅ COVERED | 001 |
| policies.md | Four-space indentation and LF line endings | ✅ COVERED | 001 |
| policies.md | Avoid .NET sync-over-async | ✅ COVERED | 001 |
| policies.md | Avoid direct `new HttpClient()`; use IHttpClientFactory | ✅ COVERED | 001 |
| policies.md | Avoid Thread.Sleep in async paths; use Task.Delay | ✅ COVERED | 001 |
| policies.md | Do not swallow catch-all .NET exceptions | ✅ COVERED | 001 |
| policies.md | Java reactive pipelines avoid blocking I/O | ❌ NOT COVERED | - |
| policies.md | Java catch-all exceptions must not be swallowed | ❌ NOT COVERED | - |

**COVERED: 70/104  ·  NOT COVERED: 34/104**

Items marked NOT COVERED are outside this .NET application's identified source
technologies/workload or require environment-specific decisions and resources not
provided for this plan. No container image is planned, so container-image scanning
and its pipeline gate are not applicable to the selected App Service deployment.
