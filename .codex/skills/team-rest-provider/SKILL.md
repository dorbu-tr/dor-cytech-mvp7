---
name: "team-rest-provider"
description: "eToro Infrastructure team REST provider patterns using PolicyRestProviderBase, Polly v7 circuit breaker, STS auth, and CCM-driven resilience. Use when implementing REST providers, external API integrations, circuit breaker, PolicyRestProviderBase, health commands, or provider DTOs for the Infrastructure team."
metadata:
  short-description: "eToro Infrastructure team REST provider patterns using PolicyRestProviderBase, Polly v7 circuit breaker, STS auth, and CCM-driven resilience. Use when implementing REST providers, external API integrations, circuit breaker, PolicyRestProviderBase, health commands, or provider DTOs for the Infrastructure team."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/rest-provider/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
<!-- TEAM-SPECIFIC: This file implements the standards defined in the corresponding core/ skill using eToro Infrastructure NuGet packages. Teams using different libraries: replace this file with your library-specific implementations. -->

# eToro REST Provider Patterns


## PolicyRestProviderBase — ALREADY IN THE PROJECT (NON-NEGOTIABLE)

`PolicyRestProviderBase` is **already present** in the template at `Providers/Abstract/PolicyRestProviderBase.cs`. Do NOT modify, delete, or reimplement it.

This class contains critical production logic:
- **Polly v7** circuit breaker (`AsyncPolicy`, `Policy.Handle<>().CircuitBreakerAsync()`) — do NOT use Polly v8 (`ResiliencePipeline`)
- Sunset header detection and deprecation warnings
- `RetryAfter` header extraction from 429 responses
- `Stopwatch`-based retry-after calculation for circuit breaker breaks
- `TryExtractCcmValue` with parse validation and logging
- Three-way exception handling: BrokenCircuitException → TooManyRequestsException, 429 → TooManyRequestsException, other → ApiDependencyException
- CCM `KeyChangedEvent` subscription for live circuit breaker reinitialization

Also already present (do NOT delete or reimplement):
- `Providers/Exceptions/TooManyRequestsException.cs`
- `Providers/Exceptions/ApiDependencyException.cs`

All REST providers calling external APIs MUST inherit from `PolicyRestProviderBase` which extends `RestProviderBase`.

### Constructor Pattern
```csharp
public class {ApiName}ApiProvider : PolicyRestProviderBase, I{ApiName}ApiProvider
{
    public {ApiName}ApiProvider(IConfigurationProvider configurationProvider, IMonitor monitor)
        : base(
            monitor,
            configurationProvider,
            "{ApiName}Api",
            configurationProvider.{ApiName}Api.CircuitBreakerMaxErrorsAllowedInARow,
            configurationProvider.{ApiName}Api.CircuitBreakerDurationOfBreakInMs)
    { }

    public override string Name => ApiName;
    public override bool IsMandatory => true;
    protected override string BaseUrl => ConfigurationProvider.{ApiName}Api.BaseUrl;
    protected override int TimeoutInMs => ConfigurationProvider.{ApiName}Api.TimeoutInMs;
    protected override string CircuitBreakerMaxErrorsAllowedInARowCcmKey =>
        Concrete.{ApiName}Api.CircuitBreakerMaxErrorsAllowedInARowCcmKey;
    protected override string CircuitBreakerDurationOfBreakInMsCcmKey =>
        Concrete.{ApiName}Api.CircuitBreakerDurationOfBreakInMsCcmKey;
}
```

### Method Pattern (with circuit breaker)
```csharp
public async Task<GetDataResponse> GetDataAsync(GetDataRequest request)
{
    return await MonitorWrapper.ExecuteActionAsync(async monitorData =>
    {
        var restRequest = new RestRequest(HttpMethod.Get, $"{RoutePrefix}/data/{request.Id}", nameof(GetDataAsync))
        {
            QueryString = new Dictionary<string, string> { ["param"] = request.Param },
            Headers = new Dictionary<string, string> { ["X-Custom"] = request.CustomHeader },
            LogAdditionalData = new { Request = request }
        };

        var response = await SendRequestGetResponseWithPolicyAsync<GetDataResponse>(restRequest);
        monitorData.Logs.Response = response.Content;
        return response.Content;
    }, new { Request = request }, catchExceptions: false);
}
```

## Registration Pattern (NON-NEGOTIABLE)

```csharp
// Main API Bootstrapper — MUST use AddRestProvider
services.AddRestProvider<I{ApiName}ApiProvider, {ApiName}ApiProvider>();

// Component Tests — use AddSingletonMock
services.AddSingletonMock<I{ApiName}ApiProvider>();

// System Tests — use AddRestProvider
services.AddRestProvider<I{Project}ApiProvider, {Project}ApiProvider>();
```

**FORBIDDEN:** `services.AddSingleton<IProvider, Provider>()` for REST providers.

## Bootstrapper Method Separation (NON-NEGOTIABLE)

The Bootstrapper has THREE separate registration methods. Each type MUST go in its correct method:

```csharp
private void RegisterDependencies(IServiceCollection services)
{
    RegisterServices(services);    // Application services
    RegisterProviders(services);   // REST providers
    RegisterJobs(services);        // Static cache loader jobs
}

// Services — application/business logic
private static void RegisterServices(IServiceCollection services)
{
    services.AddSingleton<I{Feature}Service, {Feature}Service>();
}

// Providers — REST providers ONLY
private void RegisterProviders(IServiceCollection services)
{
    RegisterMockableProviders(services);
}

// Jobs — cache loader jobs ONLY
private static void RegisterJobs(IServiceCollection services)
{
    services.AddStaticCacheLoaderJob<{Feature}CacheLoaderJob, {Feature}Cache>();
}
```

**FORBIDDEN:** Registering jobs (`AddStaticCacheLoaderJob`) inside `RegisterProviders()`. Jobs MUST go in `RegisterJobs()`.

## RestRequest Construction

- Use `QueryString` dictionary for query parameters (NOT manual string building)
- Use `Headers` dictionary for custom headers
- Use `Content` (StringContent) for POST/PUT body
- Always set `LogAdditionalData`

## Provider Organization

- **One provider per external API** — all HTTP methods in same class
- Provider naming: `I{ApiName}ApiProvider` / `{ApiName}ApiProvider`
- **FORBIDDEN:** `IPaymentServiceProvider`, `IPaymentProvider` (must end with `ApiProvider`)

## Provider DTO Naming

- `{Operation}{Resource}Request` / `{Operation}{Resource}Response` — domain-specific names, NO generic prefixes
- CORRECT: `UpdateApplicationRequest`, `GetUserDetailsResponse`, `CreateOrderRequest`
- WRONG: `ProviderUpdateRequest`, `InfraGetResponse`, `ApiProviderRequest`, `ProviderCreateRequest`
- Organized in subfolders by API:
```
Infrastructure/Providers/Dto/
├── Requests/{ApiName}/
│   └── Get{Resource}Request.cs
└── Responses/{ApiName}/
    └── Get{Resource}Response.cs
```

## Provider Response DTO Minimalism (NON-NEGOTIABLE)

Provider response DTOs MUST contain **only the fields your service actually uses**. Do NOT mirror the full upstream API response. JSON deserialization silently ignores unmapped fields — unused properties are dead code that misleads developers.

```csharp
// ❌ WRONG — mirrors entire upstream response, but only AuthApplications is used
public class GetMetadataResponse
{
    public object Keys { get; set; }              // never accessed
    public object ElevationLevels { get; set; }   // never accessed
    public AuthApplicationsData AuthApplications { get; set; }
}

// ✅ CORRECT — only the field we need
public class GetMetadataResponse
{
    public AuthApplicationsData AuthApplications { get; set; }
}
```

## Provider Single Responsibility

- Providers make SINGLE API calls only
- Pagination loops belong in Jobs/Services (Application layer)
- Business logic belongs in Application services

## Circuit Breaker Configuration

| Parameter | Recommended Default |
|-----------|-------------------|
| TimeoutInMs | 5000 |
| MaxErrorsAllowedInARow | 5 |
| DurationOfBreakInMs | 30000 |
| UseCircuitBreakerPolicy | true |

## Custom Exceptions Pattern

**Infrastructure layer** — inherit from `MonitorException`:
```csharp
public class TooManyRequestsException : MonitorException { ... }
public class ApiDependencyException : MonitorException { ... }
public class ResourceAlreadyExistsException : MonitorException { ... }
```

**Application layer** — inherit from `MonitorHandledException`:
```csharp
public class NotFoundHandledException : MonitorHandledException { ... }
public class ConflictHandledException : MonitorHandledException { ... }
public class BadRequestHandledException : MonitorHandledException { ... }
```

Pattern: Provider throws `MonitorException` → Service catches → converts to `MonitorHandledException` with correct HTTP status code.

## Health Commands

- `AddRestProvider<>()` **automatically registers** health check commands
- **FORBIDDEN:** Manual `IHealthcheckCommand` for REST providers (creates duplicates)
- Create manual health commands ONLY for: database, cache, custom business logic
- `EmptyHealthCommand` and `EmptyStatusCommand` are required in `Application/Health/`

## Authorization Header Forwarding (NON-NEGOTIABLE)

**FORBIDDEN**: `UseForwardContextProperties()` in the Bootstrapper for automatic header forwarding.

When a provider needs to call a downstream API with the user's authorization, the provider MUST **explicitly receive the Authorization token** as a parameter and set it on the `RestRequest.Headers`.

```csharp
// ✅ CORRECT — Provider explicitly receives and passes authorization
public async Task<GetDataResponse> GetDataAsync(GetDataRequest request, string authorizationToken)
{
    var restRequest = new RestRequest(HttpMethod.Get, $"{RoutePrefix}/data/{request.Id}", nameof(GetDataAsync))
    {
        Headers = new Dictionary<string, string>
        {
            ["Authorization"] = authorizationToken  // Explicitly passed
        },
        LogAdditionalData = new { Request = request }
    };

    return await SendRequestGetResponseWithPolicyAsync<GetDataResponse>(restRequest);
}

// ❌ FORBIDDEN — Relying on UseForwardContextProperties() to forward headers
// app.UseForwardContextProperties();  // NEVER use this
```

**How it flows**: Controller extracts token from `Request.GetAuthenticationResult().AccessToken` → passes to service → service passes to provider method.

## API Key Authentication for Provider Calls (Backend-to-Backend)

When your provider calls a downstream API that authenticates with an API key (not a user token), build the header internally using `ConfigurationProvider`:
```csharp
private Dictionary<string, string> BuildApiKeyHeaders()
{
    return new Dictionary<string, string>
    {
        ["X-Api-Key"] = _configurationProvider.{ApiName}Api.ApiKey
    };
}

public async Task<GetDataResponse> GetDataAsync(GetDataRequest request)
{
    return await MonitorWrapper.ExecuteActionAsync(async monitorData =>
    {
        var restRequest = new RestRequest(HttpMethod.Get, $"{RoutePrefix}/data", nameof(GetDataAsync))
        {
            Headers = BuildApiKeyHeaders(),
            LogAdditionalData = new { Request = request }
        };

        var response = await SendRequestGetResponseWithPolicyAsync<GetDataResponse>(restRequest);
        return response.Content;
    }, new { Request = request }, catchExceptions: false);
}
```

## Example Projects (Best Practice References)

The following production repos demonstrate these patterns in real services. When implementing, consult these repos for proven approaches:

| Repository | Relevant Patterns |
|------------|-------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | PolicyRestProviderBase, circuit breaker, external API providers |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | Multiple REST providers, PolicyRestProviderBase, circuit breaker |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | REST providers, external API integrations |

These repos are cloned to `.examples/` during team setup. AI agents MUST check example project code when the skill description alone is insufficient.

## Reference

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

- `dor-ctyech-mvp7.Infrastructure/Providers/Abstract/PolicyRestProviderBase.cs`
- `dor-ctyech-mvp7.Infrastructure/Providers/Concrete/ExampleApiProvider.cs`
- `dor-ctyech-mvp7.Infrastructure/Providers/Interfaces/IExampleApiProvider.cs` — provider interface pattern
- `dor-ctyech-mvp7.Infrastructure/Providers/Dto/Requests/` — request DTO organization by API subfolder
- `dor-ctyech-mvp7.Infrastructure/Providers/Dto/Responses/` — response DTO organization by API subfolder
- MCP: `get-nuget-documentation` with `infrastructure-providers-rest-nuget`
