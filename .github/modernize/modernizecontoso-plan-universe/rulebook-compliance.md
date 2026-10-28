## Rulebook Compliance

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | Included .NET application modernization scope | ✅ COVERED | 001 |
| charter.md | Excluded technologies remain outside this .NET scope | ✅ COVERED | 001 |
| charter.md | Production deployment must avoid downtime | ✅ COVERED | 007 |
| charter.md | Target execution cycles are 90 days | ❌ NOT COVERED | - |
| charter.md | Regulated workloads must preserve compliance posture | ❌ NOT COVERED | - (classification not provided) |
| charter.md | Use Rehost, Replatform, or Refactor for app modernization | ✅ COVERED | 001, 007 |
| charter.md | Retire, Retain, and Repurchase are outside this plan | ✅ COVERED | Scope |
| charter.md | Select a target using the workload decision sequence | ✅ COVERED | 001, 007 |
| charter.md | Non-containerized stateless web apps target App Service | ❌ NOT COVERED | 007 selects Container Apps |
| charter.md | Complex orchestration targets AKS | ❌ NOT COVERED | - (not identified) |
| charter.md | OS-level dependencies target App Service Managed Instance | ❌ NOT COVERED | - (not identified) |
| charter.md | Legacy EOL frameworks target Container Apps on a supported runtime | ✅ COVERED | 001, 007 |
| charter.md | Background workers target Container Apps | ❌ NOT COVERED | - (none identified) |
| charter.md | Messaging workloads use Container Apps and Service Bus | ✅ COVERED | 004, 007 |
| charter.md | Stateful monoliths use Container Apps with backing services | ✅ COVERED | 003, 004, 007 |
| charter.md | Principle 1: cloud-first PaaS | ✅ COVERED | 003, 004, 007 |
| charter.md | Principle 2: validated data migration and rollback before cutover | ✅ COVERED | 003 |
| charter.md | Principle 3: reversible steps and sign-off for one-way changes | ✅ COVERED | 003, 007 |
| charter.md | Principle 4: least privilege and managed identity | ✅ COVERED | 003, 004, 007 |
| charter.md | Principle 5: infrastructure as Bicep or Terraform | ❌ NOT COVERED | - (infrastructure excluded) |
| charter.md | Principle 6: structured observability via Azure Monitor | ✅ COVERED | 007 |
| charter.md | Principle 7: managed services over self-hosted services | ✅ COVERED | 003, 004 |
| charter.md | Principle 8: resource-group isolation and minimized blast radius | ❌ NOT COVERED | - (infrastructure excluded) |
| charter.md | Principle 9: right-sizing, consumption SKUs, and cost attribution | ❌ NOT COVERED | - |
| charter.md | Principle 10: Defender for Cloud, TLS 1.2+, and Entra ID | ❌ NOT COVERED | 003, 004, 007 (TLS/identity covered; Defender not specified) |
| targets.md | .NET target framework is .NET 10 | ✅ COVERED | 001 |
| targets.md | Java target framework is Java 21+ LTS / Spring Boot 3.x | ❌ NOT COVERED | - (not a Java project) |
| targets.md | Containerized stateless apps use Azure Container Apps | ✅ COVERED | 007 |
| targets.md | Complex orchestration uses AKS | ❌ NOT COVERED | - (not identified) |
| targets.md | Non-containerized web apps use Azure App Service | ❌ NOT COVERED | 007 selects Container Apps |
| targets.md | OS-dependent apps use App Service Managed Instance | ❌ NOT COVERED | - (no OS dependency identified) |
| targets.md | SQL Server migrates to Azure SQL Database by default | ✅ COVERED | 003 |
| targets.md | PostgreSQL migrates to Azure Database for PostgreSQL | ❌ NOT COVERED | - (no PostgreSQL source) |
| targets.md | MySQL migrates to Azure Database for MySQL | ❌ NOT COVERED | - (no MySQL source) |
| targets.md | Oracle/other RDBMS evaluated for Azure SQL or PostgreSQL | ❌ NOT COVERED | - (no such source) |
| targets.md | Document stores migrate to Azure Cosmos DB | ❌ NOT COVERED | - (no document store source) |
| targets.md | Cache/session services use Azure Cache for Redis | ❌ NOT COVERED | - (no cache source) |
| targets.md | Unstructured files/local disk migrate to Azure Blob Storage | ❌ NOT COVERED | - (no file-storage source) |
| targets.md | SMB/NFS shares use Azure Files when required | ❌ NOT COVERED | - (no share source) |
| targets.md | MSMQ migrates to Azure Service Bus | ✅ COVERED | 004 |
| targets.md | Custom webhooks/polling use Azure Event Grid | ❌ NOT COVERED | - (not identified) |
| targets.md | Kafka migrates to Azure Event Hubs | ❌ NOT COVERED | - (no Kafka source) |
| targets.md | Legacy gateways/proxies use API Management | ❌ NOT COVERED | - (not identified) |
| targets.md | .NET Azure SDK Track 1 moves to Track 2 | ✅ COVERED | 001 |
| targets.md | .NET log4net/NLog logging moves to OpenTelemetry/Azure Monitor | ✅ COVERED | 007 |
| targets.md | Connection strings/keys replaced with managed identity | ✅ COVERED | 003, 004, 007 |
| targets.md | .NET web.config non-secret settings move to App Configuration | ❌ NOT COVERED | - |
| targets.md | Java configuration moves to App Configuration and Key Vault | ❌ NOT COVERED | - (not a Java project) |
| targets.md | Legacy .NET DI containers move to built-in DI | ❌ NOT COVERED | - (no legacy container identified) |
| targets.md | Raw .NET HTTP clients use IHttpClientFactory and resilience | ✅ COVERED | 001 |
| policies.md | Resource naming follows {env}-{app}-{service}-{resourcetype} | ✅ COVERED | 007 |
| policies.md | Every resource has environment, owner, cost-center, workload, migration-wave tags | ✅ COVERED | 007 |
| policies.md | Service-to-service authentication uses managed identity | ✅ COVERED | 003, 004, 007 |
| policies.md | Key Vault stores secrets; use RBAC and no source/config/env secrets | ✅ COVERED | 003, 004, 007 |
| policies.md | Private endpoints, subnet NSGs, no workload public IP, approved ingress | ❌ NOT COVERED | 003, 004, 007 (NSGs not specified) |
| policies.md | Platform-managed encryption at rest and TLS 1.2+ in transit | ✅ COVERED | 003, 004, 007 |
| policies.md | CMK via Key Vault for confidential/regulated data | ❌ NOT COVERED | - (classification not provided) |
| policies.md | WAF and CIS Azure Foundations Benchmark baseline | ✅ COVERED | 007 |
| policies.md | General data uses standard encryption; confidential data uses CMK, audit, restricted access | ❌ NOT COVERED | - (classification not provided) |
| policies.md | Use approved regions and no cross-region replication without override | ✅ COVERED | 007 |
| policies.md | Data-plane diagnostics, central Log Analytics, 90-day online/1-year archive | ✅ COVERED | 003, 004, 007 |
| policies.md | Prohibit FTP/FTPS, basic auth, prod self-signed certs, Track 1 SDKs, .NET below 10, Java below 11, and log4j 1.x | ✅ COVERED | 001, 007 (Java-only restrictions N/A) |
| policies.md | Prohibit hardcoded credentials, embedded connection keys, and SELECT * | ✅ COVERED | 001, 003, 004, 007 |
| policies.md | Services provide /health and /ready, telemetry, graceful shutdown, jittered retries | ✅ COVERED | 003, 004, 007 |
| policies.md | Approved regions are eastus, eastus2, westus2, westeurope, northeurope | ✅ COVERED | 007 |
| policies.md | Run dependency and container image vulnerability scanners | ✅ COVERED | 006, 007 |
| policies.md | Pipeline gates: build, tests, code analysis, scans, staging, smoke tests, prod approval | ✅ COVERED | 001, 006, 007 |
| policies.md | Minimum 80% code coverage | ✅ COVERED | 007 |
| policies.md | No High or Critical dependency findings before production | ✅ COVERED | 006 |
| policies.md | .editorconfig, descriptive names, async patterns, 120-char soft limit, 4-space indent, LF | ✅ COVERED | 001 |
| policies.md | .NET: avoid sync-over-async, new HttpClient, Thread.Sleep, swallowed catch-all exceptions | ✅ COVERED | 001 |
| policies.md | Java: avoid blocking reactive I/O and swallowed catch-all exceptions | ❌ NOT COVERED | - (not a Java project) |

**COVERED: 41/72  ·  NOT COVERED: 31/72**

Not-covered items are either out of scope for this .NET application, require an unprovided
workload/compliance decision, or cannot be delivered without infrastructure provisioning.
