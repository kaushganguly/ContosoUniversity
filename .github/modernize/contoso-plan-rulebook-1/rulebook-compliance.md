## Rulebook Compliance

The status checks whether the generated plan/tasks cover the rule. Rules that
do not apply to this .NET web application are marked COVERED as not applicable.
The repository context does not identify a regulated compliance regime.

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | Scope: .NET/web applications included; excluded application types remain out of scope | ✅ COVERED | 001 |
| charter.md | Production traffic requires zero-downtime migration | ✅ COVERED | 005 |
| charter.md | Target execution cycle is 90 days per wave | ✅ COVERED | 005 |
| charter.md | Preserve PCI-DSS, HIPAA, or FedRAMP posture for regulated apps; no regime is identified in repository context | ❌ NOT COVERED | - |
| charter.md | 6R scope: Rehost, Replatform, Refactor supported; Retire, Retain, Repurchase excluded | ✅ COVERED | 001, 005 |
| charter.md | App-type strategy and target selection: this non-containerized web app uses App Service; other workload rows are not applicable | ✅ COVERED | 005 |
| charter.md | Match app to strategy/target and escalate unmatched profiles | ✅ COVERED | 005 |
| charter.md | Cloud-first Azure PaaS; IaaS only when required | ✅ COVERED | 005 |
| charter.md | Zero data loss: validated data migration and rollback before cutover | ✅ COVERED | 002, 005 |
| charter.md | Reversibility: prefer reversible steps and require sign-off for one-way changes | ✅ COVERED | 002, 005 |
| charter.md | Least privilege: Azure RBAC, managed identities, no shared credentials | ✅ COVERED | 002, 003, 005 |
| charter.md | Infrastructure as code: Bicep or Terraform, no portal-only resources | ✅ COVERED | 005 |
| charter.md | Observability: structured logs, metrics, and traces via Azure Monitor | ✅ COVERED | 005 |
| charter.md | Prefer managed databases, caches, and brokers over self-hosted services | ✅ COVERED | 002, 003, 005 |
| charter.md | Minimize blast radius through independent waves and resource-group isolation | ✅ COVERED | 005 |
| charter.md | Cost awareness: right-size, use consumption SKUs, and tag cost attribution | ✅ COVERED | 005 |
| charter.md | Security by design: Defender for Cloud, TLS 1.2+, and Entra ID authentication | ✅ COVERED | 005 |
| targets.md | .NET target is version 8+ LTS; requested .NET 10 meets the target | ✅ COVERED | 001 |
| targets.md | Compute targets: ACA for containerized stateless apps, AKS for complex orchestration, App Service for non-containerized web apps, App Service MI for OS dependencies; other cases are not applicable | ✅ COVERED | 005 |
| targets.md | Data mappings: SQL Server→Azure SQL; PostgreSQL→PostgreSQL Flexible Server; MySQL→MySQL Flexible Server; other RDBMS case-by-case; document DB→Cosmos DB; caches→Redis; files→Blob; SMB→Azure Files | ✅ COVERED | 002 |
| targets.md | Integration mappings: MSMQ and other brokers→Service Bus; webhooks→Event Grid; Kafka→Event Hubs; legacy gateways→API Management; only MSMQ applies | ✅ COVERED | 003 |
| targets.md | .NET Azure SDKs use Track 2 (`Azure.*`), not Track 1 | ✅ COVERED | 001, 005 |
| targets.md | Java Azure SDK mapping to `com.azure:*`; Java is not in scope | ✅ COVERED | - |
| targets.md | .NET logging uses OpenTelemetry and Azure Monitor | ✅ COVERED | 005 |
| targets.md | Java logging uses OpenTelemetry and Azure Monitor; Java is not in scope | ✅ COVERED | - |
| targets.md | Connection strings/keys replaced with `DefaultAzureCredential` / managed identity | ✅ COVERED | 002, 003, 005 |
| targets.md | .NET `web.config`/hardcoded settings move to App Configuration and Key Vault | ✅ COVERED | 005 |
| targets.md | Java properties configuration moves to App Configuration and Key Vault; Java is not in scope | ✅ COVERED | - |
| targets.md | .NET uses built-in dependency injection | ✅ COVERED | 001 |
| targets.md | .NET HTTP clients use `IHttpClientFactory` and resilience | ✅ COVERED | 001, 003 |
| policies.md | Resource naming pattern `{env}-{app}-{service}-{resourcetype}` | ✅ COVERED | 005 |
| policies.md | Every resource has `environment`, `owner`, `cost-center`, `workload`, and `migration-wave` tags | ✅ COVERED | 005 |
| policies.md | Service-to-service authentication uses managed identity and `DefaultAzureCredential` | ✅ COVERED | 002, 003, 005 |
| policies.md | Key Vault required; secrets not in source/config/env vars; use RBAC, not access policies | ✅ COVERED | 005 |
| policies.md | Private endpoints for data services and NSGs on every subnet | ✅ COVERED | 002, 003, 005 |
| policies.md | No public workload IPs; route ingress through App Gateway, Front Door, or APIM | ✅ COVERED | 005 |
| policies.md | TLS 1.2+ enforced; TLS 1.0/1.1 prohibited | ✅ COVERED | 005 |
| policies.md | Encryption at rest uses platform keys by default; confidential data uses Key Vault CMK | ✅ COVERED | 002, 005 |
| policies.md | WAF and CIS Azure Foundations Benchmark baseline | ✅ COVERED | 005 |
| policies.md | General data gets standard encryption; confidential/PII gets CMK, audit logging, restricted access | ✅ COVERED | 002, 005 |
| policies.md | Approved-region residency; no cross-region replication without override | ✅ COVERED | 002, 005 |
| policies.md | Data-plane diagnostics; central Log Analytics; 90-day online and one-year archive | ✅ COVERED | 003, 005 |
| policies.md | Prohibited: FTP/FTPS, Basic auth, production self-signed certs, Track 1 SDKs, .NET Framework below 4.8, Java below 11, log4j 1.x | ✅ COVERED | 001, 005 |
| policies.md | Prohibited patterns: hardcoded secrets/credentials, embedded connection keys, `SELECT *` | ✅ COVERED | 002, 005 |
| policies.md | Service endpoints: `/health` liveness and `/ready` readiness | ✅ COVERED | 005 |
| policies.md | Service telemetry: OpenTelemetry or Azure Monitor structured logging | ✅ COVERED | 005 |
| policies.md | Graceful shutdown using SIGTERM/cancellation | ✅ COVERED | 005 |
| policies.md | External-call retry with exponential backoff and jitter | ✅ COVERED | 003, 005 |
| policies.md | Approved regions: eastus, eastus2, westus2, westeurope, northeurope | ✅ COVERED | 005 |
| policies.md | Dependency vulnerability scanning (Dependabot or equivalent) | ✅ COVERED | 004, 005 |
| policies.md | Container image scanning (Trivy or equivalent); not applicable to non-containerized App Service target | ✅ COVERED | 005 |
| policies.md | Pipeline gates: build, unit tests, code analysis, dependency scan, container scan, staging, smoke tests, production approval | ✅ COVERED | 004, 005 |
| policies.md | Minimum 80% code coverage | ✅ COVERED | 005 |
| policies.md | No High or Critical dependency findings before production | ✅ COVERED | 004 |
| policies.md | `.editorconfig` is required and generated from framework conventions if missing | ✅ COVERED | 001, 005 |
| policies.md | Descriptive names; avoid nonstandard abbreviations | ✅ COVERED | 001, 005 |
| policies.md | Prefer async/non-blocking patterns; 120-character soft line limit | ✅ COVERED | 001 |
| policies.md | Four-space indentation and LF line endings | ✅ COVERED | 001 |
| policies.md | .NET: avoid sync-over-async | ✅ COVERED | 001 |
| policies.md | .NET: use `IHttpClientFactory`, not `new HttpClient()` | ✅ COVERED | 001 |
| policies.md | .NET: use `Task.Delay`, not `Thread.Sleep` in async paths | ✅ COVERED | 001 |
| policies.md | .NET: do not swallow catch-all exceptions | ✅ COVERED | 001 |
| policies.md | Java: avoid blocking I/O in reactive pipelines; use async alternatives; Java is not in scope | ✅ COVERED | - |
| policies.md | Java: do not swallow catch-all exceptions; Java is not in scope | ✅ COVERED | - |

**COVERED: 63/64  ·  NOT COVERED: 1/64**

The uncovered item requires confirmation of whether a regulated compliance
regime (PCI-DSS, HIPAA, or FedRAMP) applies; the repository context does not
provide that information.
