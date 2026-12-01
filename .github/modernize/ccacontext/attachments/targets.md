# Targets

Approved target technologies for .NET and Java modernization. Defines *what is approved* — not implementation steps (those belong in skills).

---

## Target Frameworks

| Language | Target Version | EOL Versions (must upgrade) |
|---|---|---|
| Java | 21 LTS, Spring Boot 3.x | Java below 21 must upgrade |
| .NET | 10 (ASP.NET MVC on .NET Framework 4.8 upgrades to ASP.NET Core on .NET 10) | .NET Framework 4.x, .NET Core 3.1, .NET 6 end-of-support; .NET 8 must upgrade to 10 |

---

## Target Compute Services

| Workload Type | Target | Selection Rule |
|---|---|---|
| Containerized stateless apps / APIs | **Azure Container Apps** | Scale-to-zero and managed ingress. No full Kubernetes control plane is required |
| Complex orchestration, multi-container | **Azure Kubernetes Service** | Reserved for complex multi-container orchestration, custom networking, or service mesh requirements; full Kubernetes control plane is required |
| Non-containerized web apps | **Azure App Service** | Platform-managed TLS and deployment slots. Lowest migration friction |
| Apps with OS-level dependencies | **Azure App Service Managed Instance** | COM, registry, custom installers, or RDP access via Bastion. Lift-and-improve with OS control |
| ASP.NET Core web apps (upgraded from ASP.NET MVC on .NET Framework 4.8) | **Azure App Service on Linux** | .NET applications on App Service use Linux unless a Windows-only dependency remains after migration; use a zero-downtime mechanism (deployment slot, blue-green deployment, or canary release) for production cutover |

---

## Target Data Services

Backing services for modernized applications — not standalone migration targets.

| Source | Target | When |
|---|---|---|
| SQL Server, SQL Server LocalDB | **Azure SQL Database** | Default; LocalDB moves to Azure SQL Database; Managed Instance only if instance-scoped features needed |
| PostgreSQL | **Azure Database for PostgreSQL Flexible Server** | Default for PostgreSQL |
| MySQL | **Azure Database for MySQL Flexible Server** | Default for MySQL |
| Oracle, other RDBMS | Evaluate case-by-case | Prefer Azure SQL or PostgreSQL |
| MongoDB, DynamoDB, document stores | **Azure Cosmos DB** | Multi-model NoSQL; select appropriate API |
| Memcached, self-hosted Redis, in-process caches | **Azure Managed Redis** | Distributed caching and session state |
| File shares, NFS, local disk (including local disk uploads) | **Azure Blob Storage** | Unstructured data; Hot/Cool/Archive tiers; Azure Files only if SMB/NFS mount is required |
| SMB file shares | **Azure Files** | When SMB/NFS mount semantics required |

---

## Target Integration Services

Backing services — selected when the application's messaging/eventing/API layer migrates alongside the app.

| Source | Target | When |
|---|---|---|
| RabbitMQ, MSMQ, ActiveMQ, IBM MQ | **Azure Service Bus** (MSMQ moves to a Service Bus queue) | Reliable enterprise messaging (queues, topics, sessions, dead-letter) |
| Custom webhooks, polling | **Azure Event Grid** | Reactive event-driven, push delivery |
| Kafka, high-throughput streaming | **Azure Event Hubs** | High-throughput ingestion; Kafka protocol compatible |
| Custom reverse proxies, legacy gateways | **Azure API Management** | API facade, rate limiting, auth, developer portal |

---

## Target Libraries

Source → target mappings for .NET and Java task generation.

| Category | Source | Target |
|---|---|---|
| Azure SDK (.NET) | `Microsoft.Azure.*` (Track 1) | `Azure.*` (Track 2) |
| Azure SDK (Java) | `com.microsoft.azure:*` | `com.azure:*` |
| Logging (.NET) | log4net, NLog | OpenTelemetry + Azure Monitor |
| Logging (Java) | log4j 1.x, SLF4J + Logback | OpenTelemetry + Azure Monitor |
| Auth | Connection strings, hardcoded keys | `DefaultAzureCredential` (Managed Identity) |
| Config (.NET) | `Web.config`, `app.config`, hardcoded | Azure App Configuration (settings) + Azure Key Vault (secrets) |
| Config (Java) | `application.properties`, hardcoded | Azure App Configuration + Key Vault |
| DI (.NET) | Autofac, Unity, Ninject | Built-in `Microsoft.Extensions.DependencyInjection` |
| HTTP (.NET) | Raw `HttpClient`, `WebClient`, `RestSharp` | `IHttpClientFactory` with resilience policies |


