# Charter

## Metadata

- **Name:** Contoso Modernization Rulebook

---

## Scope

**Included:** .NET and Java web applications, HTTP APIs, background workers, and their custom shared libraries. In-scope .NET applications modernize to .NET 10; in-scope Java applications modernize to Java 21 LTS. Custom libraries used by in-scope apps are in-scope.

**Excluded:** Mainframe/COBOL, desktop apps (WinForms/WPF/Electron), mobile applications, embedded/IoT, standalone database migrations, standalone data pipelines/ETL, Node.js and Python applications.

**Constraints:**

| Constraint | Rule |
|---|---|
| Applicability | Policies apply wherever relevant to an application's stack and target architecture; apply a rule only when the application matches its precondition |
| Traffic | Production cutover uses a zero-downtime mechanism such as a deployment slot, blue-green deployment, or canary release |
| Timelines | Target 90-day execution cycles per wave |
| Compliance | When a workload declares PCI-DSS, HIPAA, or APRA CPS 234 scope, preserve its compliance posture and audit controls without introducing unrelated regimes |

---

## Modernization Strategy (6R Guidelines)

Of the 6R strategies, this rulebook covers **Rehost**, **Replatform**, and **Refactor** — the three that involve app modernization. Retire, Retain, and Repurchase are outside the scope of app modernization.

Supported strategies: **Rehost** (lift-and-shift, no code changes), **Replatform** (minimal code changes — containerize, adopt managed services), **Refactor** (modify code/architecture — decompose, upgrade).

Match the application to the first fitting row. A workload row beats the generic legacy row, so a non-containerized web application stays on App Service even when its framework is end of life.

| App Type | Strategy | Target | Override |
|---|---|---|---|
| ASP.NET MVC on .NET Framework 4.8 | Refactor | ASP.NET Core on .NET 10, hosted on Azure App Service on Linux | — |
| Stateless web apps / APIs (containerized) | Replatform | Azure Container Apps | Use AKS if full Kubernetes control plane or service mesh is required |
| Stateless web apps / APIs (non-containerized) | Replatform | Azure App Service (Linux) | Use Windows only if a Windows-only dependency remains |
| Apps with OS-level dependencies (COM, registry, installers) | Rehost | Azure App Service Managed Instance | Use Container Apps or AKS if the workload can be containerized |
| Stateful monoliths | Refactor | Azure Container Apps + backing services | Use App Service if decomposition cannot fit the delivery timeline |
| Legacy (end-of-life framework) | Refactor | Supported runtime on the compute target selected above | OS-level dependencies go to App Service Managed Instance |
| Background workers & scheduled jobs | Replatform | Azure Container Apps | Use AKS for complex multi-container orchestration |
| Event-driven / messaging services | Replatform | Azure Container Apps + Azure Service Bus | Use AKS for complex multi-container orchestration |

End-of-life runtimes are always refactored to an approved runtime on the compute target matched above.

**Decision sequence:** Match app to table row → apply default unless override met → escalate to architecture review if no match.

---

## Principles

| # | Principle | Rule |
|---|---|---|
| 1 | Cloud-first | Target Azure PaaS by default; IaaS only when required |
| 2 | Zero data loss | Validated data migration and rollback plan before cutover |
| 3 | Reversibility | Prefer reversible steps; no one-way doors without sign-off |
| 4 | Least privilege by default | Authenticate with Managed Identity and Azure RBAC; never use shared keys or passwords |
| 5 | Infrastructure as code | All infra in Bicep or Terraform; no portal-only resources |
| 6 | Observability | Structured logs, metrics, distributed traces via Azure Monitor |
| 7 | Managed services | Managed databases, caches, brokers over self-hosted |
| 8 | Minimize blast radius | Small independent waves; resource group isolation |
| 9 | Cost & FinOps awareness | Right-size non-production environments and enforce approved minimum SKUs and cost tags |
| 10 | Security by design | Defender for Cloud, TLS 1.2+, Entra ID authentication |
| 11 | Zero-downtime cutover | Use deployment slots, blue-green, or canary releases for production cutovers |
