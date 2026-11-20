## Rulebook Compliance

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | In-scope .NET web applications target .NET 10 | ✅ COVERED | 001 |
| charter.md | Production cutover uses a zero-downtime mechanism | ✅ COVERED | 009 |
| charter.md | Execution wave targets 90 days | ✅ COVERED | Plan overview |
| charter.md | Preserve identified regulatory posture; do not invent one | ✅ COVERED | 008 |
| charter.md | ASP.NET MVC on .NET Framework 4.8 uses Refactor strategy | ✅ COVERED | 001, 009 |
| charter.md | ASP.NET MVC target is ASP.NET Core/.NET 10 on Linux App Service | ✅ COVERED | 001, 009 |
| charter.md | Cloud-first Azure PaaS | ✅ COVERED | 009 |
| charter.md | Zero data loss and validated rollback | ✅ COVERED | 003, 005 |
| charter.md | Prefer reversible steps | ✅ COVERED | 003 |
| charter.md | Least privilege, RBAC, and managed identity | ✅ COVERED | 003–006, 009 |
| charter.md | Infrastructure as code | ✅ COVERED | 009 |
| charter.md | Structured logs, metrics, and traces via Azure Monitor | ✅ COVERED | 009 |
| charter.md | Prefer managed services | ✅ COVERED | 003–006 |
| charter.md | Minimize blast radius with independent waves/isolation | ✅ COVERED | Plan overview, 009 |
| charter.md | Right-size resources and tag for cost attribution | ✅ COVERED | 009 |
| charter.md | Security by design, TLS 1.2+, and Entra ID | ✅ COVERED | 003–006, 009 |
| targets.md | .NET 10; MVC 4.8 upgrades to ASP.NET Core | ✅ COVERED | 001 |
| targets.md | MVC 4.8 compute target is App Service on Linux | ✅ COVERED | 009 |
| targets.md | LocalDB maps to Azure SQL Database | ✅ COVERED | 003 |
| targets.md | MSMQ maps to an Azure Service Bus queue | ✅ COVERED | 004 |
| targets.md | Local disk uploads map to Azure Blob Storage | ✅ COVERED | 005 |
| targets.md | Web.config settings/secrets map to App Configuration/Key Vault | ✅ COVERED | 006 |
| targets.md | Track 1 Azure SDK packages migrate to Track 2 | ✅ COVERED | 001 |
| targets.md | Connection-string/key authentication uses managed identity | ✅ COVERED | 003–006, 009 |
| targets.md | .NET HTTP clients use IHttpClientFactory/resilience | ✅ COVERED | 001 |
| policies.md | Resource naming and required tags | ✅ COVERED | 009 |
| policies.md | System-assigned managed identity and Azure RBAC | ✅ COVERED | 003–006, 009 |
| policies.md | Keep secrets in Key Vault; no committed/config/env secrets | ✅ COVERED | 006 |
| policies.md | HTTPS/TLS 1.2+, FTP disabled, private data endpoints, subnet NSGs | ✅ COVERED | 003–006, 009 |
| policies.md | No public workload IP; route ingress through approved gateway | ✅ COVERED | 009 |
| policies.md | Platform encryption; CMK for confidential data | ✅ COVERED | 003, 006 |
| policies.md | WAF and CIS Azure Foundations Benchmark baseline | ✅ COVERED | 008 |
| policies.md | Preserve only regulatory regimes identified by repository | ✅ COVERED | 008 |
| policies.md | Student PII treated as confidential with restricted access/audit | ✅ COVERED | 003 |
| policies.md | Approved regions; no cross-region replication without override | ✅ COVERED | 003–006, 009 |
| policies.md | Central Log Analytics diagnostics, 90-day online/1-year archive | ✅ COVERED | 003–006, 009 |
| policies.md | Prohibit .NET Framework and .NET below 10 as target runtime | ✅ COVERED | 001 |
| policies.md | Prohibit ASP.NET MVC 5 and System.Web in target | ✅ COVERED | 001 |
| policies.md | Prohibit LocalDB as deployed runtime | ✅ COVERED | 003 |
| policies.md | Prohibit MSMQ/System.Messaging on target runtime | ✅ COVERED | 004 |
| policies.md | Prohibit FTP/FTPS and Basic authentication | ✅ COVERED | 009 |
| policies.md | Prohibit legacy Microsoft.Azure.* Track 1 SDKs | ✅ COVERED | 001 |
| policies.md | App Service plan is Standard S1 or Premium v3 or higher | ✅ COVERED | 009 |
| policies.md | Azure SQL is General Purpose; no Basic/DTU tier | ✅ COVERED | 003 |
| policies.md | Service Bus is Standard or Premium | ✅ COVERED | 004 |
| policies.md | StorageV2 with environment-appropriate redundancy | ✅ COVERED | 005 |
| policies.md | Key Vault is Standard unless HSM keys are required | ✅ COVERED | 006 |
| policies.md | App Configuration is Standard | ✅ COVERED | 006 |
| policies.md | Log Analytics uses PerGB2018 | ✅ COVERED | 009 |
| policies.md | Deploy only to eastus, eastus2, or westus2 | ✅ COVERED | 009 |
| policies.md | No hardcoded secrets or credential-bearing connection strings | ✅ COVERED | 003, 006 |
| policies.md | No portal-only resources | ✅ COVERED | 009 |
| policies.md | Do not log secrets or personal data | ✅ COVERED | 001, 009 |
| policies.md | Do not introduce SELECT * | ✅ COVERED | 003, 007 |
| policies.md | Generated services expose /health and /ready | ✅ COVERED | 009 |
| policies.md | Emit logs, metrics, traces with OpenTelemetry/Azure Monitor | ✅ COVERED | 009 |
| policies.md | Graceful shutdown and retry with exponential backoff+jitter | ✅ COVERED | 004, 009 |
| policies.md | Validate data migration and provide rollback before cutover | ✅ COVERED | 003, 005 |
| policies.md | Build and test after every code change | ✅ COVERED | 001, 003–006 |
| policies.md | Dependency scan; no High/Critical findings before production | ✅ COVERED | 008 |
| policies.md | Build, tests, code analysis, scan, staging, smoke, approval gates | ✅ COVERED | 008, 009 |
| policies.md | Minimum 80% code coverage | ✅ COVERED | 002, 007 |
| policies.md | Container image scan only for containerized target | ❌ NOT COVERED | Not applicable: target is non-containerized App Service |
| policies.md | .editorconfig, descriptive names, 120-char soft limit | ✅ COVERED | 001 |
| policies.md | Async style; no sync-over-async, raw HttpClient, Thread.Sleep | ✅ COVERED | 001 |
| policies.md | Avoid catch-all exception swallowing | ✅ COVERED | 001 |

**COVERED: 65/66  ·  VIOLATED: 0/66  ·  NOT COVERED: 1/66**
