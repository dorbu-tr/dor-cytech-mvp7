---
name: "team-data-repositories"
description: "eToro Infrastructure team data repository patterns using Cosmos DB, MSSQL, Redis, and in-memory cache with the cached repository decorator. Use when implementing Cosmos DB repositories, MSSQL repositories, Redis cache, in-memory cache, cached repositories, or data access layer for the Infrastructure team."
metadata:
  short-description: "eToro Infrastructure team data repository patterns using Cosmos DB, MSSQL, Redis, and in-memory cache with the cached repository decorator. Use when implementing Cosmos DB repositories, MSSQL repositories, Redis cache, in-memory cache, cached repositories, or data access layer for the Infrastructure team."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/data-repositories/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
<!-- TEAM-SPECIFIC: This file implements the standards defined in the corresponding core/ skill using eToro Infrastructure NuGet packages. Teams using different libraries: replace this file with your library-specific implementations. -->

# eToro Data Repository & Caching Patterns


**For NuGet-specific APIs** (ICosmosProvider methods, ExpirationPolicy, etc.): consult `infra-nugets` MCP with `get-nuget-documentation`. This skill covers only project-level conventions the MCP doesn't know about.

## Repository Folder Structure

```
dor-ctyech-mvp7.Infrastructure/
├── Repositories/
│   ├── Interfaces/
│   │   ├── I{Feature}Repository.cs
│   │   └── I{Feature}CachedRepository.cs
│   ├── Concrete/
│   │   ├── {Feature}Repository.cs
│   │   └── {Feature}CachedRepository.cs
│   ├── Dto/
│   │   ├── Documents/
│   │   │   └── {Feature}Document.cs          # Cosmos DB: inherits DocumentBase
│   │   ├── Parameters/
│   │   │   └── {Action}{Feature}Parameters.cs
│   │   └── Results/
│   │       └── {Action}{Feature}Result.cs
│   └── Exceptions/
│       ├── SqlExceptionBase.cs               # MSSQL: inherits MonitorException
│       └── SqlTimeoutException.cs
```

## Repository Method Signatures (NON-NEGOTIABLE)

Repository methods MUST accept a single Parameters class and return a Result class — NOT multiple primitive parameters. This keeps method signatures clean and extensible.

**Correct:**
```csharp
Task<CreateAlertResult> CreateAlertAsync(CreateAlertParameters parameters);
Task<GetAlertsByUserResult> GetAlertsByUserAsync(GetAlertsByUserParameters parameters);
Task<AlertData> GetByIdAsync(GetAlertByIdParameters parameters);
```

**FORBIDDEN — multiple primitive parameters:**
```csharp
Task<AlertData> CreateAlertAsync(long userId, int instrumentId, decimal targetPrice, int direction);
Task<List<AlertData>> GetAlertsByUserAsync(long userId, int page, int pageSize);
```

### Parameters & Result Classes

Parameters and Result classes go in `Repositories/Dto/Parameters/` and `Repositories/Dto/Results/`:

```csharp
// Repositories/Dto/Parameters/CreateAlertParameters.cs
public class CreateAlertParameters
{
    public long UserId { get; set; }
    public int InstrumentId { get; set; }
    public decimal TargetPrice { get; set; }
    public int Direction { get; set; }
}

// Repositories/Dto/Results/CreateAlertResult.cs
public class CreateAlertResult
{
    public long AlertId { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Naming conventions:**
- Input: `{Action}{Feature}Parameters` (e.g., `CreateAlertParameters`, `GetAlertsByUserParameters`)
- Output: `{Action}{Feature}Result` (e.g., `CreateAlertResult`) or a domain data class
- Simple ID lookups may return the document/data class directly (e.g., `Task<AlertData> GetByIdAsync(GetAlertByIdParameters parameters)`)

## Bootstrapper Registration (NON-NEGOTIABLE)

Repositories go in `RegisterRepositories()` — NOT in `RegisterProviders()` or `RegisterServices()`:

```csharp
private void RegisterDependencies(IServiceCollection services)
{
    RegisterServices(services);       // Application services + event services
    RegisterProviders(services);      // REST providers ONLY
    RegisterRepositories(services);   // Data repositories (Cosmos, MSSQL, cached)
    RegisterJobs(services);           // Static cache loader jobs
}

private static void RegisterRepositories(IServiceCollection services)
{
    services.AddSingleton<I{Feature}Repository, {Feature}Repository>();
}
```

## Bootstrapper Virtual Methods for Data Dependencies

Each data dependency has virtual `Add*` + `Use*` methods — this enables component test overrides:

| Dependency | Add Method | Use Method | NuGet MCP Doc |
|-----------|-----------|-----------|---------------|
| Cosmos DB | `AddCosmos(services)` | `UseCosmos(app)` | `infrastructure-providers-document-db-cosmos-nuget` |
| InMemory Cache | `AddInMemoryCache<T>(services)` | `UseInMemoryCache<T>(app)` | `infrastructure-caching-nuget` |
| Redis Cache | `AddRedis(services)` | `UseRedisAsync(app)` | `infrastructure-caching-nuget` |

**MSSQL has no virtual method** — uses `SqlConnection` directly. Mock at repository interface level.

## ComponentTestBootstrapper Override Pattern

Each virtual method gets a no-op or mock override in tests:

```csharp
// Cosmos DB
protected override void AddCosmos(IServiceCollection services)
    => services.AddSingletonMock<ICosmosProvider>();
protected override void UseCosmos(IApplicationBuilder app) { }

// Redis
protected override void AddRedis(IServiceCollection services)
    => services.AddSingletonMock<IRedisCacheRepository<T>>();
protected override Task UseRedisAsync(IApplicationBuilder app) => Task.CompletedTask;

// MSSQL — no override needed, mock the repo interface in RegisterMockableProviders
services.AddSingletonMock<I{Feature}MssqlRepository>();

// Cached repo — mock at interface level
services.AddSingletonMock<I{Feature}CachedRepository>();
```

## MonitorWrapper ComponentType

All data repositories: `ComponentType.DatabaseRepository` (not `Service` or `Provider`).

## MSSQL Pattern (NOT in any MCP — Microsoft.Data.SqlClient is not an eToro NuGet)

Direct ADO.NET with stored procedures:
- Connection per operation: `await using var connection = new SqlConnection(connectionString)`
- `CommandType.StoredProcedure` for all operations
- `command.CommandTimeout` from ConfigurationProvider
- Exception hierarchy: `SqlExceptionBase : MonitorException` → `SqlTimeoutException` (error code -2)
- Map results with `SqlDataReader.GetOrdinal` + typed getters

## Two-Tier Cached Repository Pattern

InMemory (L1) + Redis (L2) — architectural pattern, not NuGet-specific:

```
Get:  L1 hit → return | L1 miss → L2 hit → populate L1 → return | both miss → caller fetches
Set:  Set L1 + Set L2 (Redis errors caught and logged, don't break flow)
```

For `IInMemoryCacheRepository<T>` and `IRedisCacheRepository<T>` API details, consult MCP: `infrastructure-caching-nuget`.

## Example Projects (Best Practice References)

The following production repos demonstrate these patterns in real services. When implementing, consult these repos for proven approaches:

| Repository | Relevant Patterns |
|------------|-------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | Cosmos DB repositories, document storage |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | Data access layer, repository patterns |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | MSSQL repositories, Redis cache, two-tier caching |

These repos are cloned to `.examples/` during team setup. AI agents MUST check example project code when the skill description alone is insufficient.

## Reference

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

- `dor-ctyech-mvp7.Infrastructure/Repositories/Concrete/ExampleRepository.cs` — Cosmos DB repository
- `dor-ctyech-mvp7.Infrastructure/Repositories/Interfaces/IExampleRepository.cs` — Cosmos repository interface
- `dor-ctyech-mvp7.Infrastructure/Repositories/Concrete/ExampleMssqlRepository.cs` — ADO.NET stored procedure
- `dor-ctyech-mvp7.Infrastructure/Repositories/Interfaces/IExampleMssqlRepository.cs` — MSSQL repository interface
- `dor-ctyech-mvp7.Infrastructure/Repositories/Concrete/ExampleCachedRepository.cs` — Two-tier caching (L1+L2)
- `dor-ctyech-mvp7.Infrastructure/Repositories/Interfaces/IExampleCachedRepository.cs` — Cached repository interface
- `dor-ctyech-mvp7.Infrastructure/Repositories/Dto/Documents/ExampleDocument.cs` — DocumentBase model
- `dor-ctyech-mvp7.Infrastructure/Repositories/Dto/Parameters/` — Repository Parameters classes
- `dor-ctyech-mvp7.Infrastructure/Repositories/Dto/Results/` — Repository Result classes
- `dor-ctyech-mvp7.Api/Bootstrap/Bootstrapper.cs` — registration + virtual methods
- MCP: `infrastructure-providers-document-db-cosmos-nuget` for Cosmos DB API
- MCP: `infrastructure-caching-nuget` for Redis + InMemory cache API
