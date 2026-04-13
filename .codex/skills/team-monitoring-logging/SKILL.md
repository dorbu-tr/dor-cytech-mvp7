---
name: "team-monitoring-logging"
description: "eToro Infrastructure team monitoring and logging patterns using MonitorWrapper, IMonitor, and SensitiveData attributes. Use when implementing MonitorWrapper, IMonitor, SensitiveData annotations, structured logging, metrics, or monitoring discipline for the Infrastructure team."
metadata:
  short-description: "eToro Infrastructure team monitoring and logging patterns using MonitorWrapper, IMonitor, and SensitiveData attributes. Use when implementing MonitorWrapper, IMonitor, SensitiveData annotations, structured logging, metrics, or monitoring discipline for the Infrastructure team."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/monitoring-logging/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
<!-- TEAM-SPECIFIC: This file implements the standards defined in the corresponding core/ skill using eToro Infrastructure NuGet packages. Teams using different libraries: replace this file with your library-specific implementations. -->

# eToro Monitoring & Logging Patterns


## IMonitorWrapper Pattern

Services MUST use `IMonitorWrapper` (NOT `IMonitor` directly).

### Field Declaration
```csharp
private readonly IMonitorWrapper _monitorWrapper; // CORRECT
// private readonly IMonitor _monitor; // FORBIDDEN
```

### Constructor Pattern
`IMonitor monitor` MUST be the **LAST** parameter:
```csharp
public {Feature}Service(
    I{ApiName}ApiProvider {apiName}ApiProvider,
    IConfigurationProvider configurationProvider,
    IMonitor monitor)  // LAST parameter
{
    _{apiName}ApiProvider = {apiName}ApiProvider;
    _configurationProvider = configurationProvider;
    _monitorWrapper = new MonitorWrapper(monitor, ComponentType.Service, nameof({Feature}Service));
}
```

### Method Wrapping
Every public async method MUST use monitoring with `monitorData` (NEVER discard with `_`):
```csharp
public async Task<MethodResult> MethodAsync(MethodParameters parameters)
{
    return await _monitorWrapper.ExecuteActionAsync(async monitorData =>
    {
        var result = // ... business logic ...

        monitorData.Logs.ResourceId = result.ResourceId;
        monitorData.Logs.ItemCount = result.Items.Count;

        return result;
    }, new { parameters.ResourceId }, catchExceptions: false);
}
```

### monitorData.Logs — Investigative Logging (MANDATORY)
`monitorData.Logs` is dynamic (`ExpandoObject`). Write **specific scalar fields** that help investigate the flow in production logs.

**MUST log (scalar fields only):**
- Collection counts: `monitorData.Logs.ResourceCount = resources.Count`
- Key identifiers: `monitorData.Logs.CreatedResourceId = result.ResourceId`
- Cache hit/miss: `monitorData.Logs.CacheHit = cache != null`
- Lookup outcomes: `monitorData.Logs.UserFound = user != null`
- Request charges (Cosmos): `monitorData.Logs.RequestCharge = response.RequestCharge`
- Status/outcome: `monitorData.Logs.Status = result.Status`

**NEVER log:**
- Entire result objects (`monitorData.Logs.Result = result`) — they may contain large nested objects or collections that bloat logs
- Large collections (raw list items) — log the count instead
- Full request/response bodies from external APIs
- Sensitive data (passwords, tokens, PII without `[SensitiveData]`)

### ComponentType Selection
| Class Type | ComponentType |
|------------|---------------|
| Application Services | `ComponentType.Service` |
| Jobs / Cache Loaders | `ComponentType.Job` |
| REST Providers | Handled by `PolicyRestProviderBase` |
| Controllers | Handled by MVC Monitor middleware |

## SensitiveData Attribute Pattern

**Rule: PII → Mask, Secrets → Hash. No exceptions.**

```csharp
using eToro.Infrastructure.Logging.Attributes;
using eToro.Infrastructure.Logging.Enumerations;

public class AuthRequest
{
    [SensitiveData(SensitiveDataAction.Mask)]   // PII → Mask
    public string Username { get; set; }

    [SensitiveData(SensitiveDataAction.Hash)]   // Secret → Hash
    public string Password { get; set; }
}
```

### Classification Table

| Category | Action | Properties |
|----------|--------|------------|
| PII - Identity | `Mask` | email, phone, firstName, lastName, address |
| PII - Government IDs | `Mask` | ssn, nationalId, passportNumber |
| PII - Financial | `Mask` | creditCard, bankAccount, iban |
| Secrets - Auth | `Hash` | password, apiKey, clientSecret |
| Secrets - Tokens | `Hash` | accessToken, refreshToken, sessionToken |
| Secrets - Crypto | `Hash` | encryptionKey, privateKey, signingKey |

## Logging Discipline

- During development: Add diagnostic logs
- At phase end: Clean up for production
- NEVER log sensitive data — use `[SensitiveData]` attribute
- Structured logging with contextual properties
- Log levels: Debug (dev), Info (production events), Warn (recoverable), Error (failures)
- No string interpolation in log message templates

## Dynamic Sensitive Properties

Configure in `IConfigurationProvider.IMonitoring.SensitiveProperties`:
```csharp
public ISet<SensitiveData> SensitiveProperties => _ccm
    .GetJsonValue<ISet<string>>("Monitoring_SensitiveProperties")
    .Select(property => new SensitiveData(property, SensitiveDataAction.Mask))
    .ToHashSet();
```

## Application Exception Pattern (MonitorHandledException)

### Rules:
- Error codes MUST be **PascalCase** (e.g., `"ResourceNotFound"`) — NEVER `"RESOURCE_NOT_FOUND"`
- Messages MUST be **static strings** (e.g., `"Resource not found"`) — NEVER embed data like `$"Resource {id} not found"`
- Contextual data goes in `IDictionary<string, object> data` parameter — passed to base constructor
- Constructor accepts `IDictionary<string, object> data = null`

### Correct Pattern:
```csharp
public sealed class ApplicationNotFoundException : MonitorHandledException
{
    public ApplicationNotFoundException(IDictionary<string, object> data = null)
        : base("Application not found", HttpStatusCode.NotFound, "ApplicationNotFound", data, Level.Warn)
    {
    }
}

// Throwing with contextual data:
throw new ApplicationNotFoundException(new Dictionary<string, object> { ["ClientId"] = clientId });
```

### WRONG (do NOT do this):
```csharp
// WRONG: SCREAMING_SNAKE_CASE error code + data embedded in message
throw new MonitorHandledException($"Application {clientId} not found", HttpStatusCode.NotFound, "APPLICATION_NOT_FOUND", logLevel: Level.Warn);
```

## Example Projects (Best Practice References)

The following production repos demonstrate these patterns in real services. When implementing, consult these repos for proven approaches:

| Repository | Relevant Patterns |
|------------|-------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | MonitorWrapper, IMonitor, SensitiveData, logging discipline |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | MonitorWrapper, IMonitor, SensitiveData, logging discipline |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | MonitorWrapper, IMonitor, SensitiveData, logging discipline |

These repos are cloned to `.examples/` during team setup. AI agents MUST check example project code when the skill description alone is insufficient.

## Reference

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

- `dor-ctyech-mvp7.Application/Services/Concrete/ExamplesService.cs` — MonitorWrapper constructor, ExecuteActionAsync wrapping on all methods
- `dor-ctyech-mvp7.Application/Events/Concrete/ExampleEventsService.cs` — MonitorWrapper with ComponentType.MessageHandler
- `dor-ctyech-mvp7.Application/Exceptions/ResourceNotFoundException.cs` — MonitorHandledException with IDictionary data pattern
- MCP: `get-nuget-documentation` with `infrastructure-monitoring-nuget`
- MCP: `get-nuget-documentation` with `infrastructure-logging-nuget`
