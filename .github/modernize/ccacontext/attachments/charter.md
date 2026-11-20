# Charter

## Metadata

- **Name:** Contoso Organization Modernization Policies

---

## Scope

**Included:** .NET and Java web applications, HTTP APIs, and background workers. In-scope .NET applications modernize to .NET 10; in-scope Java applications modernize to Java 21 LTS. Custom libraries used by in-scope apps are in-scope.

**Excluded:** Mainframe/COBOL, desktop apps (WinForms/WPF/Electron), mobile applications, embedded/IoT, standalone database migrations, standalone data pipelines/ETL, Node.js and Python applications.

**Constraints:**

| Constraint | Rule |
|---|---|
| Applicability | Apply a rule only when the application matches its precondition |
| Traffic | Production cutover uses a zero-downtime mechanism such as a deployment slot, blue-green deployment, or canary release |
| Timelines | Target 90-day execution cycles per wave |
| Compliance | If a repository identifies PCI-DSS, HIPAA, or FedRAMP scope, preserve that compliance posture; do not invent a regime the repository does not identify |

---

## Modernization Strategy (6R Guidelines)

Of the 6R strategies, this rulebook covers **Rehost**, **Replatform**, and **Refactor** — the three that involve app modernization. Retire, Retain, and Repurchase are outside the scope of app modernization.

Supported strategies: **Rehost** (lift-and-shift, no code changes), **Replatform** (minimal code changes — containerize, adopt managed services), **Refactor** (modify code/architecture — decompose, upgrade).

Match the application to the first fitting row. A workload row beats the generic legacy row, so a non-containerized web application stays on App Service even when its framework is end of life.

| App Type | Strategy | Target | Override |
|---|---|---|---|
| ASP.NET MVC on .NET Framework 4.8 | Refactor | ASP.NET Core on .NET 10, hosted on Azure App Service on Linux | — |
| Stateless web apps / APIs (containerized) | Replatform | Container Apps | Complex orchestration goes to AKS |
| Stateless web apps / APIs (non-containerized) | Replatform | App Service | — |
| Apps with OS-level dependencies (COM, registry, custom installers) | Rehost | App Service Managed Instance | If it can be containerized, use Container Apps or AKS |
| Stateful monoliths | Refactor | Container Apps plus backing services | If it cannot be decomposed in the timeline, use App Service |
| Legacy (end-of-life framework) | Refactor | Supported runtime on the compute target selected above | OS-level dependencies go to App Service Managed Instance |
| Background workers / jobs | Replatform | Container Apps | Complex orchestration goes to AKS |
| Event-driven / messaging | Replatform | Container Apps plus Service Bus | Complex orchestration goes to AKS |

**Decision sequence:** Match app to table row → apply default unless override met → escalate to architecture review if no match.

---

## Principles

| # | Principle | Rule |
|---|---|---|
| 1 | Cloud-first | Target Azure PaaS by default; IaaS only when required |
| 2 | Zero data loss | Validated data migration and rollback plan before cutover |
| 3 | Reversibility | Prefer reversible steps; no one-way doors without sign-off |
| 4 | Least privilege | Azure RBAC + managed identities; no shared credentials |
| 5 | Infrastructure as code | All infra in Bicep or Terraform; no portal-only resources |
| 6 | Observability | Structured logs, metrics, distributed traces via Azure Monitor |
| 7 | Managed services | Managed databases, caches, brokers over self-hosted |
| 8 | Minimize blast radius | Small independent waves; resource group isolation |
| 9 | Cost awareness | Right-size resources; consumption SKUs; tag for cost attribution |
| 10 | Security by design | Defender for Cloud, TLS 1.2+, Entra ID authentication |
