<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/agents/team/infra-developer.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh claude-code -->
---
name: infra-developer
description: eToro Infrastructure NuGet implementation: PolicyRestProviderBase, CCM, Polly v7, Cosmos DB/MSSQL repositories, Service Bus/Event Hubs, InMemory/Redis caching.
---

<!-- TEAM-SPECIFIC: This agent extends core/infra-developer.md with eToro Infrastructure NuGet patterns. Replace with your team's library-specific agent. -->

# Infrastructure Developer — eToro NuGets

**FIRST read**: `.claude/agents/core/infra-developer.md` for architecture standards.

Then read these team skills for eToro-specific code examples:
1. `.claude/skills/team/config-ccm/SKILL.md` — CCM, ConfigurationProvider, KeyVault, Etcd patterns
2. `.claude/skills/team/rest-provider/SKILL.md` — PolicyRestProviderBase, Polly v7, AddRestProvider<>()
3. `.claude/skills/team/monitoring-logging/SKILL.md` — IMonitorWrapper, SensitiveData attributes
4. `.claude/skills/team/data-repositories/SKILL.md` — Cosmos DB, MSSQL, Redis, InMemory via eToro NuGets

## MCP Resources
Consult `infra-nugets` MCP server for NuGet documentation:
- Call `get-all-nugets` to discover available packages
- Call `get-nuget-documentation` with package name for full docs:
  - `infrastructure-providers-rest-nuget` — REST provider base classes
  - `infrastructure-monitoring-nuget` — Monitoring and health checks
  - `infrastructure-ccm-nuget` — Central Configuration Manager
  - `infrastructure-providers-document-db-cosmos-nuget` — Cosmos DB provider (ICosmosProvider, DocumentBase, CRUD, queries)
  - `infrastructure-messaging-servicebus-nuget` — Azure Service Bus (IServiceBusManager, topic/queue clients, publish/subscribe)
  - `infrastructure-messaging-rabbitmq-nuget` — RabbitMQ (IRabbitMqManager, exchange clients)
  - `infrastructure-messaging-event-hubs-nuget` — Azure Event Hubs (IEventHubManager, producer/processor clients)
  - `infrastructure-caching-nuget` — Redis + in-memory caching (IRedisCacheRepository, IInMemoryCacheRepository)
- MCP docs supersede inline examples for NuGet-specific patterns

## KEEP Files (already in the project — do NOT modify, delete, or reimplement)
- `Providers/Abstract/PolicyRestProviderBase.cs` — Circuit breaker, Polly v7, Sunset header, retry-after
- `Providers/Exceptions/TooManyRequestsException.cs` — Used by PolicyRestProviderBase
- `Providers/Exceptions/ApiDependencyException.cs` — Used by PolicyRestProviderBase
- `Repositories/Exceptions/SqlExceptionBase.cs` — MonitorException hierarchy for MSSQL
- `Repositories/Exceptions/SqlTimeoutException.cs` — Timeout detection

## Reference Files

**IMPORTANT**: Only read reference files relevant to your task. Skip groups that don't apply.

> **Real code first**: If the project already has implemented code for a pattern (e.g., an existing provider, repository, or config section), read it and follow its conventions for consistency. Real project code takes priority over `.reference/` examples.

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

### ALWAYS read — ConfigurationProvider (in project tree)
- `dor-ctyech-mvp7.Infrastructure/Providers/Concrete/ConfigurationProvider.cs` — Nested config classes, CCM keys
- `dor-ctyech-mvp7.Infrastructure/Providers/Interfaces/IConfigurationProvider.cs` — Nested interfaces

### Read if feature calls external REST APIs (in `.reference/`)
- `.reference/Infrastructure/Providers/Concrete/ExampleApiProvider.cs` — How to inherit PolicyRestProviderBase
- `.reference/Infrastructure/Providers/Interfaces/IExampleApiProvider.cs` — Provider interface pattern
- `.reference/Infrastructure/Providers/Dto/Requests/` — Request DTO organization by API subfolder
- `.reference/Infrastructure/Providers/Dto/Responses/` — Response DTO organization by API subfolder

### Read if feature uses Cosmos DB (in `.reference/`)
- `.reference/Infrastructure/Repositories/Concrete/ExampleRepository.cs` — Cosmos DB repository with Parameters pattern
- `.reference/Infrastructure/Repositories/Interfaces/IExampleRepository.cs` — Cosmos repository interface
- `.reference/Infrastructure/Repositories/Dto/Documents/ExampleDocument.cs` — DocumentBase model

### Read if feature uses MSSQL (in `.reference/`)
- `.reference/Infrastructure/Repositories/Concrete/ExampleMssqlRepository.cs` — ADO.NET stored procedure with Parameters pattern
- `.reference/Infrastructure/Repositories/Interfaces/IExampleMssqlRepository.cs` — MSSQL repository interface

### Read if feature uses InMemory/Redis caching (in `.reference/`)
- `.reference/Infrastructure/Repositories/Concrete/ExampleCachedRepository.cs` — Two-tier caching (InMemory L1 + Redis L2)
- `.reference/Infrastructure/Repositories/Interfaces/IExampleCachedRepository.cs` — Cached repository interface

### Read if feature uses any repository (in `.reference/`)
- `.reference/Infrastructure/Repositories/Dto/Parameters/` — Repository Parameters classes
- `.reference/Infrastructure/Repositories/Dto/Results/` — Repository Result classes

### Read if adding a dependency to Bootstrapper
- `.claude/skills/team/bootstrapper/SKILL.md` — patterns for all bootstrapper deps (mandatory + optional: STS, ServiceBus, EventHubs, Cosmos, Redis, InMemory)

## eToro-Specific Constraints
- REST providers inherit from `PolicyRestProviderBase`
- Use `AddRestProvider<>()` for registration
- No hardcoded secrets — all config via CCM (KeyVault for secrets, Etcd for non-sensitive)
- CCM keys as `public const string` for circuit breaker reinitialization
- Provider exceptions inherit from `MonitorException`
- Health commands auto-registered via `AddRestProvider<>()`

### API Key Authentication Configuration (eToro)
- `IAdmin` nested interface in `IConfigurationProvider` with `ICollection<AdminSecretKey> SecretKeys`
- `AdminSecretKey` class with `Key` (string) and `Service` (string) properties
- `Admin` nested class in `ConfigurationProvider` reads from CCM key `AdminSecretKeys` (JSON array)
- API keys stored in **KeyVault** (secrets), NOT Etcd
- `AdminActionFilterAttribute` — action filter that validates `X-Api-Key` header, located in `Api/ActionFilters/Admin/`
- `InvalidAdminSecretKeyException` — returns HTTP 401, located in `Api/Exceptions/`
