# Service Constitution — Team-Specific (eToro Infrastructure NuGets)
<!-- TEAM-SPECIFIC: This file extends constitution.md with eToro Infrastructure NuGet-specific rules. Teams using different libraries: replace this file with your library-specific rules while keeping constitution.md intact. -->
<!-- Version: 1.0.0 | Split from constitution.md v3.1.0 -->

## Multi-Agent Architecture — Specific Files

**Subagents** (own isolated context window, split into core/ + team/):
- `core/infra-developer.md` + `team/infra-developer.md` — Infrastructure layer
- `core/app-developer.md` + `team/app-developer.md` — Application layer
- `core/api-developer.md` + `team/api-developer.md` — API layer
- `core/test-developer.md` + `team/test-developer.md` — Component + System tests

**Team Skills** (detailed HOW patterns with eToro infra NuGets):
- `team/config-ccm` — ConfigurationProvider, CCM, secrets classification
- `team/rest-provider` — REST providers, circuit breaker, health commands
- `team/data-repositories` — Cosmos DB, MSSQL, Redis, InMemory cache, repository patterns
- `team/component-testing` — Component test architecture, bootstrapper, mocking
- `team/system-testing` — System test architecture, STS OAuth
- `team/api-controllers` — Controller pattern, DTOs, validation, extension methods
- `team/monitoring-logging` — MonitorWrapper, SensitiveData, logging

---

## Session Initialization (AI MUST READ FIRST)

### MCP Auto-Installation (REQUIRED AT SESSION START)

At session start, test EACH MCP independently and auto-install missing ones:

**Step 1: Test each MCP independently**
- Test `infra-nugets`: call `get-all-nugets` → AVAILABLE or UNAVAILABLE
- Test `api-discovery`: call `etoro-get-all-repositories` → AVAILABLE or UNAVAILABLE

**Step 2: If BOTH available** → proceed silently.

**Step 3: If one or both UNAVAILABLE:**
1. Locate the MCP configuration file for your IDE:
   - **Cursor**: `~/.cursor/mcp.json`
   - **Claude Code**: `~/.claude/mcp.json` or project `.mcp.json`
   - **Other IDEs**: Check IDE documentation for MCP server configuration
2. Create the config file with `{"mcpServers": {}}` if missing
3. Check which entries are missing:
   - `infra-nugets` missing → add: `{"type": "http", "url": "http://int-etoro-infrastructure-nugets-mcp.dev.local/"}`
   - `api-discovery` missing → add: `{"type": "http", "url": "http://int-etoro-services-mcp.dev.local/"}`
4. Write back (preserve all existing entries)
5. Inform user which MCPs were configured and to restart their IDE
6. If entries exist but tools still unavailable → VPN or restart needed

### MCP Documentation Authority

When `infra-nugets` MCP is available, it is **authoritative** for NuGet-specific patterns:

| Tool | Purpose | When to Use |
|------|---------|-------------|
| `get-all-nugets` | Full catalog of infrastructure NuGets | Session start, package discovery |
| `get-nuget-documentation` | Full docs for specific NuGet | When implementing with a specific NuGet |

**Precedence**: MCP docs supersede constitution inline examples for NuGet-specific details. Constitution remains authoritative for project structure, naming, testing, and architecture.

---

## Example Projects — Best Practice References (NON-NEGOTIABLE)

The following production repos are the **canonical examples** of how the Infrastructure team builds services. When in doubt about a pattern, convention, or approach — look at how these repos do it:

| Repository | Purpose | Best Examples Of |
|------------|---------|------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | STS metadata service | PolicyRestProviderBase, STS auth, ConfigurationProvider, Cosmos DB, static caching |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | KYC facade | REST providers, AdminActionFilter, multiple external APIs, complex orchestration |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | STS identity provider | STS auth, MSSQL repositories, Redis caching, circuit breaker patterns |

**How agents MUST use example projects**:
1. **Pattern discovery** — before implementing a new pattern, check if an example project already implements it. If it does, follow that approach exactly.
2. **Convention alignment** — naming conventions, folder structure, DI registration patterns, error handling — all MUST match the example projects.
3. **Conflict resolution** — if a skill describes a pattern differently than the example project, the example project wins (it's production-tested code).
4. **New patterns** — for patterns not covered by skills or `.reference/`, clone and study the example project code.

---

## NuGet Version Policy (NON-NEGOTIABLE)

Latest stable release ONLY. FORBIDDEN: `-beta`, `-preview`, `-rc`, `-alpha`.

**Discovery**: `get-all-nugets` → `get-nuget-documentation` (MCP-first). Always-required: CCM, Monitoring.Mvc, Logging, Metrics, Tests.Component, Tests.System.

---

## appsettings.json (NON-NEGOTIABLE)

`appsettings.json` MUST contain ONLY CCM bootstrap config (KeyVaults + Etcds). All app config via CCM.

---

## ConfigurationProvider — eToro CCM Implementation

- CCM keys as `public const string` for circuit breaker reinitialization
- Subscribe to `ICcm.KeyChanged` and expose via `KeyChangedEvent`
- Use `_ccm.GetValue<T>()`, `_ccm.GetValueOrDefault<T>()`, `_ccm.GetJsonValueOrDefault<T>()`
- Secrets in KeyVault, non-sensitive in Etcd

> See team skill: `team/config-ccm` for complete CCM patterns.

---

## Testing Stack (NON-NEGOTIABLE)

**Stack**: NUnit 4.4.0, Moq 4.20.72, **Shouldly 4.3.0** (MUST use for ALL assertions — NUnit Assert FORBIDDEN except `Assert.Ignore()`).

**Test API provider**: MUST inherit `RestProviderBase`. Direct `HttpClient` usage in tests is FORBIDDEN.

> See team skill: `team/component-testing` for eToro test infrastructure patterns.

---

## Monitoring — eToro MonitorWrapper

Every async method in Application services MUST use `IMonitorWrapper.ExecuteActionAsync`. `IMonitor monitor` MUST be the LAST constructor parameter. Store as `IMonitorWrapper` (NOT `IMonitor`).

> See team skill: `team/monitoring-logging` for IMonitorWrapper patterns.

---

## External Dependencies — eToro REST Provider

**Circuit breaker**: All REST providers MUST use `PolicyRestProviderBase` with Polly circuit breaker.

**Registration**: MUST use `AddRestProvider<>()` (NOT `AddSingleton`). Health commands auto-registered.

**MonitorHandledException pattern**: Controllers MUST NOT return status results directly. Throw custom exceptions inheriting `MonitorHandledException`. Unhandled exceptions automatically return 500.

> See team skill: `team/rest-provider` for PolicyRestProviderBase, circuit breaker, exception patterns.

---

## Logging — eToro SensitiveData Attribute

- Use `[SensitiveData]` attribute from `eToro.Infrastructure.Logging.Attributes`
- `[SensitiveData(SensitiveDataAction.Mask)]` for PII
- `[SensitiveData(SensitiveDataAction.Hash)]` for secrets

> See team skill: `team/monitoring-logging` for SensitiveData classification table and patterns.

---

## Template Files: KEEP vs Reference (NON-NEGOTIABLE)

Some template files are **already present in the project** and contain critical production logic. Their code MUST NOT be modified, deleted, or reimplemented.

**KEEP files** (already in the project — do NOT modify, delete, or reimplement):

| File | Why |
|------|-----|
| `Infrastructure/Providers/Abstract/PolicyRestProviderBase.cs` | Complex circuit breaker, Sunset header, retry-after, CCM reinitialization — Polly v7 `AsyncPolicy` |
| `Infrastructure/Providers/Exceptions/TooManyRequestsException.cs` | RetryAfterInSeconds property used by PolicyRestProviderBase |
| `Infrastructure/Providers/Exceptions/ApiDependencyException.cs` | ApiName property used by PolicyRestProviderBase |
| `Infrastructure/Repositories/Exceptions/SqlExceptionBase.cs` | MonitorException hierarchy for MSSQL |
| `Infrastructure/Repositories/Exceptions/SqlTimeoutException.cs` | Timeout detection (error code -2) |

**FORBIDDEN**: Deleting, reimplementing, or simplifying these files. Using Polly v8 APIs (`ResiliencePipeline`, `ResiliencePipelineBuilder`) instead of the existing Polly v7 code.

**Reference files** (in `.reference/` folder — agents read for implementation patterns):

| File | Pattern to follow |
|------|-------------------|
| `.reference/Infrastructure/Providers/Concrete/ExampleApiProvider.cs` | How to inherit PolicyRestProviderBase |
| `.reference/Infrastructure/Repositories/Concrete/ExampleRepository.cs` | Cosmos DB repository with Parameters pattern |
| `.reference/Infrastructure/Repositories/Concrete/ExampleMssqlRepository.cs` | ADO.NET stored procedure with Parameters pattern |
| `Infrastructure/Providers/Concrete/ConfigurationProvider.cs` | Nested config classes, CCM keys (stays in project tree) |
| `Infrastructure/Providers/Interfaces/IConfigurationProvider.cs` | Nested interfaces (stays in project tree) |

---

## Required Client Headers (NON-NEGOTIABLE)

### STS-Protected Endpoints (Client-Facing)
| Header | Required | Notes |
|--------|----------|-------|
| `Authorization` | Yes | Raw STS token (NOT Bearer) |
| `ApplicationIdentifier` | Yes | Client app identifier |
| `ApplicationVersion` | Yes | Client version |
| `AccountType` | Yes | User account type |

### API Key-Protected Endpoints (Backend-to-Backend)
| Header | Required | Notes |
|--------|----------|-------|
| `X-Api-Key` | Yes | Admin secret key validated against `IConfigurationProvider.Admin.SecretKeys` |

**Authorization header forwarding**: When a provider needs to call a downstream API with the user's authorization, the provider MUST explicitly receive and pass the Authorization token. Do NOT rely on `UseForwardContextProperties()`.

**FORBIDDEN**: `UseForwardContextProperties()` in the Bootstrapper for automatic header forwarding.

---

## Authentication — eToro Implementation (NON-NEGOTIABLE)

### STS Token Authentication (Client-Facing Endpoints)
- `AddSts()` + `UseStsAsync()` in Bootstrapper
- `[Authentication]` on every client-facing controller action
- GCID from `Request.GetAuthenticationResult().Gcid`
- Component tests: `services.AddStsMock()` + `X-STS-MOCKED-VALIDATE-RESPONSE` header
- System tests: Real STS OAuth tokens via `StsOAuthApiProvider`

### API Key Authentication (Backend-to-Backend Endpoints)
For endpoints where the caller is a backend service (not a client with an STS token):
- `[AdminActionFilter]` attribute instead of `[Authentication]`
- Validates `X-Api-Key` header against `IConfigurationProvider.Admin.SecretKeys` (from CCM/KeyVault)
- `AdminSecretKey` model has `Key` (the secret) and `Service` (caller identity for monitoring)
- Invalid/missing key → `InvalidAdminSecretKeyException` → HTTP 401
- No GCID from auth — if needed, GCID comes from route/query parameters
- `AdminActionFilterAttribute` in `Api/ActionFilters/Admin/`
- `InvalidAdminSecretKeyException` in `Api/Exceptions/`
- Component tests: mock `IConfigurationProvider.Admin.SecretKeys`, pass API key string directly
- System tests: read API key from `ISystemTestConfigurationProvider.ApiKey` (CCM)

> See team skill: `team/api-controllers` for AdminActionFilter pattern, `team/config-ccm` for IAdmin config pattern.

---

## Request Validation — Complete Pattern Catalog

### ErrorMessageConsts (REQUIRED constants):
- `RequestBodyIsRequired` — body null check
- `FieldIsRequiredFormat` — field required
- `FieldMustNotBeEmptyFormat` — optional field provided but empty
- `FieldMaxLengthFormat` — string too long
- `InvalidUriFormat` — invalid URI
- `EmptyCollection` — collection empty
- `FieldMustBePositiveFormat` — number must be > 0
- `DuplicateCollectionItemsFormat` — collection has duplicates
- `InvalidGuid` — invalid GUID format
- `AtLeastOneFieldRequired` — PUT with no fields
- `FieldMustBeValidFormat` — invalid enum/value

### Validation Patterns:
- **Required field**: `if (string.IsNullOrWhiteSpace(X))` → FieldIsRequiredFormat
- **Max length**: `if (X.Length > FieldsMaxLength.X)` → FieldMaxLengthFormat
- **URI format**: `if (!Uri.IsWellFormedUriString(X, UriKind.Absolute))` → InvalidUriFormat
- **Collection required**: `if (Items == null || Items.Count == 0)` → EmptyCollection
- **Positive ID**: `if (Items.Any(i => i.Id <= 0))` → FieldMustBePositiveFormat
- **No duplicates**: `if (Items.Select(i => i.Id).Distinct().Count() != Items.Count)` → DuplicateCollectionItemsFormat
- **Per-item validation**: `foreach (var item in Items)` → validate each item
- **Optional but not empty**: `if (X != null && string.IsNullOrWhiteSpace(X))` → FieldMustNotBeEmptyFormat
- **At least one field (PUT)**: `if (A == null && B == null && C == null)` → AtLeastOneFieldRequired
- **GUID route param**: `if (ClientId == Guid.Empty)` → InvalidGuid

---

## CRUD Endpoint Patterns (NON-NEGOTIABLE)

| HTTP | Route Pattern | Return | Auth |
|------|--------------|--------|------|
| GET (list) | `api/v1/{resources}` | `Ok(result.Externalize())` | `[Authentication]` |
| GET (detail) | `api/v1/{resources}/{id}` | `Ok(result.Externalize())` | `[Authentication]` |
| POST (create) | `api/v1/{resources}` | `Created("", result.Externalize())` | `[Authentication]` |
| PUT (update) | `api/v1/{resources}/{id}` | `Ok(result.Externalize())` | `[Authentication]` |
| DELETE | `api/v1/{resources}/{id}` | `NoContent()` | `[Authentication]` |

---

## Namespace Alias Convention

When API and Infrastructure layers have DTOs with the same name, use namespace aliases:
```csharp
using ApiRequests = MyProject.Api.Dto.Requests;
using ProviderRequests = MyProject.Infrastructure.Providers.Dto.Requests.MyApi;
```

---

## Provider Name Property Pattern

Provider `Name` property MUST use the `ApiName` constant (NOT `GetType().Name` or `nameof()`):
```csharp
private const string ApiName = "StsMetadataApi";
public override string Name => ApiName;
```

---

## Reference Examples (`.reference/` folder)

Template example files live in `.reference/` at the repo root — organized by layer (Api/, Application/, Infrastructure/, etc.). These are NOT compiled code. Agents read them for implementation patterns.

**How agents use references**:
1. **Real code first** — if the project already has implemented code for a pattern (e.g., an existing controller or provider), agents read and follow that for consistency.
2. **Example projects second** — check the team's example projects (sts-metadata-front-api, kyc-facade-api, sts-idp-api) in `.examples/` for proven production patterns.
3. **`.reference/` for new patterns** — if the pattern doesn't yet exist in the project or example repos, agents read the example from `.reference/`.

**Phase 7 cleanup**: Remove any remaining Example registrations from `Bootstrapper.cs` and clean unused code. The `.reference/` folder persists permanently — it's needed for future features.

---

## Security Review Gate (NON-NEGOTIABLE)

Every service MUST pass the Security Agent review after plan completion and before task generation. The review evaluates data classification, cluster placement, authentication, PII handling, dependency sensitivity, and service type against the Security Agent MVP Ruleset. The plan.md MUST include a **Service Security Profile** section with mandatory declarations — this is the primary input for security validation before any code exists.

- **Auto-approved** services proceed to implementation
- **Auto-rejected** services MUST resolve all violations before proceeding
- **Manual-review** services require security architect sign-off

The Cytech agent GitHub Action enforces the same rules on PR, blocking merge for Auto-reject verdicts.

> See core skill: `security-review` for the complete ruleset. See core skill: `cluster-deployment` for cluster placement validation.

---

## Anti-patterns — eToro-Specific (DO NOT DO)

- Using any framework other than NUnit + Shouldly for tests
- NUnit `Assert` class (use Shouldly)
- Missing MonitorWrapper on public async methods
- Beta/preview/RC/alpha NuGet versions
- Missing `[Authentication]` attribute on STS-protected actions
- Missing `[AdminActionFilter]` attribute on API key-protected actions
- Using `[Authentication]` on backend-to-backend endpoints that should use `[AdminActionFilter]`
- `Bearer` prefix in Authorization header
- `AddSingleton<>()` for REST providers (use `AddRestProvider<>()`)
- Custom Health/Ping/Readiness/Liveness controllers (provided by Monitoring.Mvc)
- Template placeholder files left after implementation
- Missing `KeyChangedEvent`
- Direct `_metrics.Counter`/`Gauge`/`Timer` (infrastructure handles metrics)
- `[SensitiveData(Hash)]` on PII (use `Mask`) or `[SensitiveData(Mask)]` on secrets (use `Hash`)
- Storing secrets in Etcd (use KeyVault)
- Using `UseForwardContextProperties()` in Bootstrapper — pass Authorization explicitly
- Registering jobs (`AddStaticCacheLoaderJob`) in `RegisterProviders()` — jobs MUST go in `RegisterJobs()`
- Using LINQ `.Where()` to filter static cache items by list-property membership — build a reverse-index dictionary instead
- Using `JsonConvert.DeserializeObject<T>()` around `GetValueOrDefault()` for simple JSON — use `GetJsonValueOrDefault<T>`
- Reimplementing `PolicyRestProviderBase` from scratch — it is already in the project
- Using Polly v8 (`ResiliencePipeline`, `ResiliencePipelineBuilder`) — template uses Polly v7 (`AsyncPolicy`)

---

## Governance

This team constitution extends `constitution.md`. Both MUST be loaded together. Amendments to this file do NOT require changes to constitution.md.

**Version**: 1.0.0 | **Split from**: constitution.md v3.1.0
