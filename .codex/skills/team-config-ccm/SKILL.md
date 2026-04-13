---
name: "team-config-ccm"
description: "eToro Infrastructure team configuration patterns using a single IConfigurationProvider implementation with CCM, KeyVault, and Etcd. Use when implementing ConfigurationProvider, CCM configuration, secrets management, appsettings.json bootstrap, KeyVault secrets, or Etcd configuration for the Infrastructure team."
metadata:
  short-description: "eToro Infrastructure team configuration patterns using a single IConfigurationProvider implementation with CCM, KeyVault, and Etcd. Use when implementing ConfigurationProvider, CCM configuration, secrets management, appsettings.json bootstrap, KeyVault secrets, or Etcd configuration for the Infrastructure team."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/config-ccm/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
<!-- TEAM-SPECIFIC: This file implements the standards defined in the corresponding core/ skill using eToro Infrastructure NuGet packages. Teams using different libraries: replace this file with your library-specific implementations. -->

# eToro ConfigurationProvider & CCM Patterns


## IConfigurationProvider Interface Pattern

The `IConfigurationProvider` interface MUST be a **single file** containing ALL nested configuration interfaces.

**File:** `dor-ctyech-mvp7.Infrastructure/Providers/Interfaces/IConfigurationProvider.cs`

Required nested interfaces:
- `IMonitoring` — Logging, metrics, region, application name, SensitiveProperties
- `IApplicationInsights` — InstrumentationKey
- `IFeature` — UseCircuitBreakerPolicy, default value properties
- `I{ApiName}Api` — One per external API: BaseUrl, TimeoutInMs, CircuitBreaker settings
- `IStsValidationApi`, `IStsMetadataApi`, `IStsRevocationApi`, `IStsRevocationEventsServiceBus` — STS config
- `IService` — Cache refresh intervals and other service-specific config
- `KeyChangedEvent` — Event for CCM configuration changes

### Interface Example Structure
```csharp
public interface IConfigurationProvider
{
    IMonitoring Monitoring { get; }
    IApplicationInsights ApplicationInsights { get; }
    IFeature Feature { get; }
    I{ApiName}Api {ApiName}Api { get; }
    // ... more API configs
    event EventHandler<KeyChangedEventArgs> KeyChangedEvent;
}

public interface IMonitoring
{
    string ApplicationName { get; }
    string TeamName { get; }
    Level LoggerLevel { get; }
    VerbosityLevel VerbosityLevel { get; }
    string MetricsServer { get; }
    int MetricsPort { get; }
    ISet<SensitiveData> SensitiveProperties { get; }
    bool GlobalExceptionHandlerContentLoggingEnabled { get; }
    string Region { get; }
    bool IsDevelopment { get; }
}

public interface IFeature
{
    bool UseCircuitBreakerPolicy { get; }
    // Add default value properties (e.g., DefaultItemsPerPage, MaxItemsPerPage)
}

public interface I{ApiName}Api
{
    string BaseUrl { get; }
    int TimeoutInMs { get; }
    int CircuitBreakerMaxErrorsAllowedInARow { get; }
    int CircuitBreakerDurationOfBreakInMs { get; }
}
```

## ConfigurationProvider Implementation Pattern

**File:** `dor-ctyech-mvp7.Infrastructure/Providers/Concrete/ConfigurationProvider.cs`

MUST be named exactly `ConfigurationProvider` (NOT `AppConfigurationProvider`). Contains ALL nested classes in the same file.

### Rules:
- Named exactly `ConfigurationProvider`
- ALL nested config classes in the same file
- Subscribe to `ICcm.KeyChanged` and expose via `KeyChangedEvent`
- CCM keys as `public const string` for circuit breaker reinitialization
- Config class naming: `{ApiName}Api` (e.g., `PaymentApi`, NOT `PaymentServiceApi`)

### CCM Value Access Methods
| Data Type | Required | Optional with Default |
|-----------|----------|----------------------|
| Primitives (string, int, bool, enum) | `GetValue<T>()` | `GetValueOrDefault<T>(key, default)` |
| Simple JSON (list, object) | `GetJsonValue<T>()` | `GetJsonValueOrDefault<T>(key, default)` |
| Complex JSON (needs post-processing or caching) | Cached deserialization pattern | Cached deserialization pattern |

### Simple JSON Config Values (GetJsonValueOrDefault)

For JSON config values that need a default and don't require post-processing (e.g., `List<string>`, simple objects), use CCM's built-in `GetJsonValueOrDefault<T>`:

```csharp
public List<string> SupportedFlows =>
    _ccm.GetJsonValueOrDefault("SupportedFlows", new List<string> { "Code" });

public List<string> AllowedOrigins =>
    _ccm.GetJsonValueOrDefault("AllowedOrigins", new List<string> { "https://default.example.com" });
```

**FORBIDDEN**: Manually wrapping `JsonConvert.DeserializeObject<T>()` around `GetValueOrDefault()` for simple JSON values:
```csharp
// ❌ WRONG — manual deserialization when CCM has a built-in method
public List<string> SupportedFlows =>
    JsonConvert.DeserializeObject<List<string>>(_ccm.GetValueOrDefault("SupportedFlows", "[\"Code\"]"));

// ✅ CORRECT — use GetJsonValueOrDefault
public List<string> SupportedFlows =>
    _ccm.GetJsonValueOrDefault("SupportedFlows", new List<string> { "Code" });
```

### Cached Deserialization Pattern (for complex JSON config values)

Use the cached deserialization pattern ONLY when the JSON value needs post-processing (e.g., building a dictionary, transforming the data) or when re-deserialization on every access is too expensive:

```csharp
private string _configRaw;
private Dictionary<int, ConfigItem> _configById;

public Dictionary<int, ConfigItem> ConfigById
{
    get
    {
        RefreshIfChanged();
        return _configById;
    }
}

private void RefreshIfChanged()
{
    var raw = _ccm.GetValueOrDefault("ConfigKey", DefaultJson);
    if (_configRaw != raw)
    {
        _configRaw = raw;
        var items = JsonConvert.DeserializeObject<List<ConfigItem>>(raw);
        _configById = items.ToDictionary(x => x.Id);
    }
}
```

## Secrets Classification

| Data Type | Store In | Examples |
|-----------|----------|----------|
| Passwords, credentials | **KeyVault** | DB passwords, service account credentials |
| API keys, client secrets | **KeyVault** | Third-party API keys, OAuth client secrets |
| Tokens, certificates | **KeyVault** | Signing keys, encryption certificates |
| Connection strings | **KeyVault** | Database URIs with credentials |
| Base URLs | **Etcd** | `https://int-payment-api.dev.local` |
| Timeouts, thresholds | **Etcd** | `5000` (ms), `100` (max page size) |
| Feature flags | **Etcd** | `true` / `false` |

## Api appsettings.json Pattern

The `appsettings.json` MUST contain ONLY CCM bootstrap configuration:
```json
{
  "Ccm": {
    "KeyVaults": [{ "Name": "KeyVault", "Uri": "https://stg-{service-name}-api-kv-we.vault.azure.net" }],
    "Etcds": [{ "Name": "Etcd", "EnvironmentKeyName": "EtcdEnvironment", ... }]
  }
}
```

**FORBIDDEN:** Application-specific config, logging config, connection strings in appsettings.json.

## Service Bus Configuration Pattern

For services that publish/subscribe to Azure Service Bus, add a dedicated config section:

### Interface
```csharp
public interface I{Feature}ServiceBus
{
    string ClientNamePrefix { get; }
    string ConnectionString { get; }
    int RetryMaxAttempts { get; }
    int RetryIntervalDelayInMs { get; }
    int RetryIntervalMaxDelayInMs { get; }
    int TopicMaxSizeInMb { get; }
    string {Feature}TopicName { get; }
}
```

### Implementation
```csharp
public sealed class {Feature}ServiceBus : I{Feature}ServiceBus
{
    private readonly ICcm _ccm;
    public {Feature}ServiceBus(ICcm ccm) => _ccm = ccm;

    public string ClientNamePrefix => "{service-name}";
    public string ConnectionString => _ccm.GetValue("{ServiceName}ServiceBusConnectionString");
    public int RetryMaxAttempts => _ccm.GetValueOrDefault("{ServiceName}ServiceBusRetryMaxAttempts", 5);
    public int RetryIntervalDelayInMs => _ccm.GetValueOrDefault("{ServiceName}ServiceBusRetryIntervalDelayInMs", 100);
    public int RetryIntervalMaxDelayInMs => 1000;
    public int TopicMaxSizeInMb => 1024;
    public string {Feature}TopicName => _ccm.GetValueOrDefault("{Feature}TopicName", "{feature-events}");
}
```

**Secrets**: `ConnectionString` → **KeyVault**. Topic names, retry settings → **Etcd**.

## Event Hub Configuration Pattern

For services that publish events to Azure Event Hubs using managed identity:

### Interface
```csharp
public interface I{Feature}EventHub
{
    string FullyQualifiedNamespace { get; }
    string EventHubName { get; }
    int RetryOptionMaximumRetries { get; }
    double RetryOptionDelayInSeconds { get; }
    string ProducerName { get; }
    string EventDomain { get; }
}
```

### Implementation
```csharp
public sealed class {Feature}EventHub : I{Feature}EventHub
{
    private readonly ICcm _ccm;
    public {Feature}EventHub(ICcm ccm) => _ccm = ccm;

    public string FullyQualifiedNamespace => _ccm.GetValue("{ServiceName}EventHubFullyQualifiedNamespace");
    public string EventHubName => _ccm.GetValue("{ServiceName}EventHubName");
    public int RetryOptionMaximumRetries => _ccm.GetValueOrDefault("{ServiceName}EventHubRetryMaxRetries", 3);
    public double RetryOptionDelayInSeconds => _ccm.GetValueOrDefault<double>("{ServiceName}EventHubRetryDelaySeconds", 3);
    public string ProducerName => "{service-name}-producer";
    public string EventDomain => "{ServiceName}";
}
```

**Auth**: `DefaultAzureCredential` (managed identity) — no connection strings. `FullyQualifiedNamespace` → **Etcd**. `EventHubName` → **Etcd**.

## MSSQL Database Configuration Pattern

For services that use MSSQL with direct ADO.NET (Microsoft.Data.SqlClient):

### Interface
```csharp
public interface I{Feature}Db
{
    string ConnectionString { get; }
    int TimeoutInSeconds { get; }
}
```

### Implementation
```csharp
public sealed class {Feature}Db : I{Feature}Db
{
    private readonly ICcm _ccm;
    public {Feature}Db(ICcm ccm) => _ccm = ccm;

    public string ConnectionString => _ccm.GetValue("{ServiceName}DbConnectionString");
    public int TimeoutInSeconds => _ccm.GetValueOrDefault("{ServiceName}DbTimeoutInSeconds", 30);
}
```

**Secrets**: `ConnectionString` → **KeyVault**. `TimeoutInSeconds` → **Etcd**.

## In-Memory Cache Configuration Pattern

For services that use per-item in-memory caching (different from Static.Caching periodic bulk refresh):

### Interface
```csharp
public interface I{Feature}Cache
{
    int MaxSizeInMb { get; }
    int MaxItemsCount { get; }
    int AbsoluteExpirationInSeconds { get; }
}
```

### Implementation
```csharp
public sealed class {Feature}Cache : I{Feature}Cache
{
    private readonly ICcm _ccm;
    public {Feature}Cache(ICcm ccm) => _ccm = ccm;

    public int MaxSizeInMb => _ccm.GetValueOrDefault("{Feature}CacheMaxSizeInMb", 10);
    public int MaxItemsCount => _ccm.GetValueOrDefault("{Feature}CacheMaxItemsCount", 10000);
    public int AbsoluteExpirationInSeconds => _ccm.GetValueOrDefault("{Feature}CacheAbsoluteExpirationInSeconds", 86400);
}
```

All cache config → **Etcd** (no secrets).

## Redis Cache Configuration Pattern

For services that use Redis distributed caching:

### Interface
```csharp
public interface I{Feature}Redis
{
    string ConnectionString { get; }
    int DatabaseNumber { get; }
    TimeSpan ConnectTimeout { get; }
    TimeSpan AsyncTimeout { get; }
    int AbsoluteExpirationInSeconds { get; }
}
```

### Implementation
```csharp
public sealed class {Feature}Redis : I{Feature}Redis
{
    private readonly ICcm _ccm;
    public {Feature}Redis(ICcm ccm) => _ccm = ccm;

    public string ConnectionString => _ccm.GetValue("{ServiceName}RedisConnectionString");
    public int DatabaseNumber => 0;
    public TimeSpan ConnectTimeout => TimeSpan.FromMilliseconds(_ccm.GetValueOrDefault("{ServiceName}RedisConnectTimeoutInMs", 15000));
    public TimeSpan AsyncTimeout => TimeSpan.FromMilliseconds(_ccm.GetValueOrDefault("{ServiceName}RedisAsyncTimeoutInMs", 2000));
    public int AbsoluteExpirationInSeconds => _ccm.GetValueOrDefault("{ServiceName}RedisAbsoluteExpirationInSeconds", 3600);
}
```

**Secrets**: `ConnectionString` → **KeyVault**. Timeouts and expiration → **Etcd**.

## Cosmos DB Configuration Pattern

For services that use Cosmos DB document storage, add a dedicated config section:

### Interface
```csharp
public interface I{Feature}DocumentDb
{
    string Url { get; }
    string PrimaryKey { get; }
    int TimeoutInMs { get; }
    string DbId { get; }
    string Region { get; }
}
```

### Implementation
```csharp
public sealed class {Feature}DocumentDb : I{Feature}DocumentDb
{
    private readonly ICcm _ccm;
    public {Feature}DocumentDb(ICcm ccm) => _ccm = ccm;

    public string Url => _ccm.GetValue("{ServiceName}DocumentDbUrl");
    public string PrimaryKey => _ccm.GetValue("{ServiceName}DocumentDbPrimaryKey");
    public int TimeoutInMs => _ccm.GetValueOrDefault("{ServiceName}DocumentDbTimeoutInMs", 10000);
    public string DbId => "{service-name}";
    public string Region => _ccm.GetValue("{ServiceName}DocumentDbRegion");
}
```

**Secrets**: `Url`, `PrimaryKey` → **KeyVault**. `TimeoutInMs` → **Etcd**. `DbId` → hardcoded. `Region` → **Etcd**.

## Admin / API Key Configuration Pattern

For services that expose backend-to-backend endpoints authenticated via `X-Api-Key` header:

### Interface
```csharp
public interface IAdmin
{
    ICollection<AdminSecretKey> SecretKeys { get; }
}

public class AdminSecretKey
{
    public string Key { get; set; }
    public string Service { get; set; }
}
```

### Implementation
```csharp
public sealed class Admin : IAdmin
{
    private readonly ICcm _ccm;

    public Admin(ICcm ccm) => _ccm = ccm;

    public ICollection<AdminSecretKey> SecretKeys => _ccm.GetJsonValue<ISet<AdminSecretKey>>("AdminSecretKeys");
}
```

### CCM Value Format
```json
[
  { "Key": "secret-key-for-service-a", "Service": "ServiceA" },
  { "Key": "secret-key-for-service-b", "Service": "ServiceB" }
]
```

**Secrets**: `AdminSecretKeys` → **KeyVault** (contains secret keys). The `Service` field identifies the caller for audit/monitoring.

## Anti-Patterns

| Anti-Pattern | Correct Pattern |
|-------------|----------------|
| `IAppConfigurationProvider` | `IConfigurationProvider` |
| `AppConfigurationProvider` | `ConfigurationProvider` |
| Multiple config provider files | Single file each for interface and implementation |
| Missing `IFeature.UseCircuitBreakerPolicy` | Always include it |
| Missing `KeyChangedEvent` | Always expose in interface |
| Hardcoded secrets in code | All secrets via CCM/KeyVault |
| Config values in appsettings.json | Only CCM bootstrap in appsettings.json |
| `JsonConvert.DeserializeObject<T>(GetValueOrDefault(...))` for simple JSON | Use `GetJsonValueOrDefault<T>(key, default)` |

## Example Projects (Best Practice References)

The following production repos demonstrate these patterns in real services. When implementing, consult these repos for proven approaches:

| Repository | Relevant Patterns |
|------------|-------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | ConfigurationProvider, CCM, secrets, KeyVault, Etcd |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | ConfigurationProvider, CCM, secrets, KeyVault, Etcd |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | ConfigurationProvider, CCM, secrets, KeyVault, Etcd |

These repos are cloned to `.examples/` during team setup. AI agents MUST check example project code when the skill description alone is insufficient.

## Reference

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

- `dor-ctyech-mvp7.Infrastructure/Providers/Concrete/ConfigurationProvider.cs` (includes ExampleApi, ExampleServiceBus, ExampleDocumentDb)
- `dor-ctyech-mvp7.Infrastructure/Providers/Interfaces/IConfigurationProvider.cs` (includes all nested interfaces)
- MCP: `get-nuget-documentation` with `infrastructure-ccm-nuget`
- MCP: `get-nuget-documentation` with `infrastructure-messaging-servicebus-nuget` (Service Bus patterns)
- MCP: `get-nuget-documentation` with `infrastructure-providers-document-db-cosmos-nuget` (Cosmos DB patterns)
