# Policies

Enforceable standards and hard boundaries for .NET and Java modernization. Every policy here is validatable against generated artifacts.

---

## Naming & Metadata Standards

**Pattern:** Name resources `{env}-{app}-{service}-{resourcetype}`
Example: `dev-orders-web-app`

| Segment | Values |
|---|---|
| `{env}` | `dev`, `stg`, `prod` |
| `{app}` | Workload identifier |
| `{service}` | Component name (`api`, `web`) |
| `{resourcetype}` | CAF abbreviation (`rg`, `app`, `kv`) |

**Required tags** on every resource: `environment`, `owner`, `cost-center`, `workload`, `migration-wave`.

---

## Security Requirements

**Identity:** Use Managed Identity and `DefaultAzureCredential` for Azure access. Use a system-assigned managed identity and Azure RBAC. Managed Identity required for all service-to-service auth. Credentials, passwords, and connection secrets must not be committed to source control. Connection strings with embedded keys (`AccountKey=`, `SharedAccessKey=`) are prohibited. Service principal secrets permitted only for CI/CD with 90-day rotation.

**Secrets:** Store secrets in Azure Key Vault. No secrets in source, config files, or env vars. Enforce Azure RBAC everywhere; Key Vault access via RBAC (Secrets User / Crypto User); disable Key Vault access policies and storage shared-key access.

**Network:** Use HTTPS and TLS 1.2 or higher. Disable FTP/FTPS and public Blob container access. A SQL password, a storage AccountKey, and a Service Bus SharedAccessKey must not be used. Use Private Endpoints for data and secret services (SQL, Storage, Key Vault, Service Bus) in production. NSGs on every subnet. No public IPs on workloads — route through App Gateway, Front Door, or APIM. TLS 1.0/1.1 prohibited.

**Encryption:** At rest — platform-managed keys default; CMK via Key Vault for confidential/regulated data. In transit — TLS 1.2+ mandatory.

---

## Compliance Requirements

**Baseline:** WAF and CIS Azure Foundations Benchmark.

**Regulatory regimes:** When a workload declares PCI-DSS, HIPAA, or APRA CPS 234 scope, preserve its compliance posture and audit controls without introducing unrelated regimes.

**Data classification:**

| Level | Applies | Controls |
|---|---|---|
| General | Default | Standard encryption |
| Confidential | PII, financial, health | CMK, audit logging, restricted access |

**Data residency:** Approved regions only (see Guardrails). No cross-region replication without override.

**Audit logging:** Send diagnostic logs to Log Analytics. Diagnostic settings on all data-plane operations. Central Log Analytics workspace. 90-day online retention, 1-year archive.

---

## Guardrails (Hard Boundaries)

### Prohibited Technologies

| Technology | Reason |
|---|---|
| .NET Framework, including 4.8, and .NET below 10 | Target runtime is .NET 10 |
| ASP.NET MVC 5 and System.Web, including HttpPostedFileBase and Server.MapPath | Not supported on the approved runtime |
| SQL Server LocalDB as a deployed runtime | Not available as an Azure runtime |
| MSMQ and System.Messaging | Windows-only and unavailable on the approved runtime |
| FTP / FTPS | Insecure; use managed storage |
| Basic authentication, hardcoded credentials, and key-based connection strings | Security violation; use Managed Identity |
| Legacy Azure SDKs in the Microsoft.Azure.* (Track 1) family | Deprecated |
| App Service Free, Shared, and Basic plans | Do not support deployment slots |
| Azure SQL Basic and DTU tiers for new databases | Not an approved SKU |
| Service Bus Basic | Missing the enterprise features required by this standard |
| App Configuration Free for shared environments | No service-level agreement for shared configuration |
| Log Analytics Free, Standalone, and PerNode SKUs | Retired pricing tiers |
| Self-signed certificates in production | Trust chain violation |
| Java below 21 for applications in modernization scope | Target runtime is Java 21 LTS |
| log4j 1.x | EOL, multiple known vulnerabilities |

### Prohibited Patterns

| Pattern | Reason |
|---|---|
| Hardcoded secrets/credentials | Security violation |
| Connection strings with passwords, AccountKey, or SharedAccessKey | Use Managed Identity |
| Portal-only resources | Provision all infrastructure with Bicep or Terraform |
| Logging secrets or personal data | Do not log secrets or personal data |
| `SELECT *` | Performance/coupling risk |

### Required Elements

Required:
- `/health` and `/ready` endpoints
- Logs, metrics, and traces emitted with OpenTelemetry and Azure Monitor
- Graceful shutdown (SIGTERM / cancellation token)
- Retry all external and Azure service calls with exponential backoff and jitter

#### Cloud Resources

- All infrastructure provisioned with Bicep or Terraform
- Production cutover uses a zero-downtime mechanism such as a deployment slot, blue-green deployment, or canary release
- Diagnostic logs sent to Log Analytics
- Structured logs, metrics, and distributed traces sent to Azure Monitor and a central Log Analytics workspace

#### Approved Azure SKUs

Apply these tiers to every application. Do not select a SKU below the minimum.

| Service | Non-Production | Production (Minimum) |
|---|---|---|
| App Service plan | Standard (S1) | Premium v3 (P0v3 or larger) |
| Azure SQL Database | General Purpose (Serverless allowed) | General Purpose (Provisioned) |
| Azure Managed Redis | Balanced (B0) | Balanced (B1 or larger) |
| Service Bus | Standard | Standard or Premium |
| Storage account (`StorageV2`) | `Standard_LRS` | `Standard_ZRS` or `Standard_GRS` (`Premium_LRS` for low latency) |
| Key Vault | Standard | Standard (Premium only when HSM keys are required) |
| App Configuration | Standard | Standard |
| Log Analytics | `PerGB2018` (pay-as-you-go) | `PerGB2018` (pay-as-you-go) |

### Approved Regions

`australiaeast`, `australiasoutheast` — deploy only in these regions (AU data residency).

---

## Validation & Quality Gates

**Build and test:** Build the application and run unit/integration tests after every code change.

**Template validation:** Validate all Bicep or Terraform templates before deployment.

**Smoke tests:** Verify smoke tests on a staging slot or preview revision before production cutover.

**Required scanners:** Container image scanning (Trivy or equivalent) only when the selected target is containerized; dependency vulnerability scanning (Dependabot or equivalent). Scan dependencies before production.

**Pipeline gates:** Build, unit tests, code analysis, dependency scan, container scan (only when the selected target is containerized), staging deployment, smoke tests, production deployment with approval gate. Minimum 80% code coverage.

**Confidence thresholds:** No High or Critical findings in dependency scan before production.

---

## Coding Style Guidelines

General principles:

- `.editorconfig` required; generate from framework conventions if missing
- Descriptive names, no abbreviations unless domain-standard
- Prefer async/non-blocking patterns; 120-char soft line limit
- 4-space indent, LF line endings

### .NET
- Sync-over-async (`Task.Result`, `.GetAwaiter().GetResult()`) — deadlock risk
- Use the platform dependency-injection container and `IHttpClientFactory`; do not construct a new `HttpClient`
- `Thread.Sleep` in async paths — blocks threadpool; use `Task.Delay`
- Catch-all `catch(Exception)` without rethrow — swallows errors

### Java
- Blocking I/O in reactive pipelines — use `CompletableFuture` or reactive alternatives
- Catch-all `catch(Exception)` without rethrow — swallows errors
