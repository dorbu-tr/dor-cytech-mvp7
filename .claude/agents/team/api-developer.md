<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/agents/team/api-developer.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh claude-code -->
---
name: api-developer
description: eToro API layer implementation: MonitorHandledException, AdminActionFilter, STS authentication, SensitiveData attributes.
---

<!-- TEAM-SPECIFIC: This agent extends core/api-developer.md with eToro Infrastructure NuGet patterns. Replace with your team's library-specific agent. -->

# API Developer — eToro NuGets

**FIRST read**: `.claude/agents/core/api-developer.md` for architecture standards.

Then read these team skills for eToro-specific code examples:
1. `.claude/skills/team/api-controllers/SKILL.md` — eToro controller patterns, MonitorHandledException, AdminActionFilter
2. `.claude/skills/team/monitoring-logging/SKILL.md` — MonitorWrapper, SensitiveData attributes

## Reference Files

**IMPORTANT**: Only read reference files relevant to your task. Skip groups that don't apply.

> **Real code first**: If the project already has implemented code for a pattern (e.g., an existing controller, request DTO, or extension), read it and follow its conventions for consistency. Real project code takes priority over `.reference/` examples.

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

### ALWAYS read — Controller + request/response pipeline (in `.reference/`)
- `.reference/Api/Controllers/ExamplesController.cs` — Full controller: Validate→Internalize→Service→Externalize flow
- `.reference/Api/Dto/Requests/GetResourceDetailRequest.cs` — STS-protected request with [FromRoute], [FromQuery], Validate() (Internalize in Extensions)
- `.reference/Api/Dto/Responses/GetResourceDetailResponse.cs` — Detail response pattern
- `.reference/Api/Extensions/GetResourceDetailExtensions.cs` — Internalize() + Externalize() pattern
- `dor-ctyech-mvp7.Api/Enumerations/ErrorCode.cs` — ErrorCode enum pattern (stays in project tree)
- `dor-ctyech-mvp7.Api/Constants/ErrorMessageConsts.cs` — Reusable error message format strings (stays in project tree)
- `dor-ctyech-mvp7.Api/Constants/FieldsMaxLength.cs` — Max length constants (stays in project tree)

### Read if feature has list/collection endpoints (in `.reference/`)
- `.reference/Api/Dto/Responses/GetResourcesResponse.cs` — List response pattern (top-level response only)
- `.reference/Api/Dto/Data/ResourceItem.cs` — Nested data object pattern: lives in Dto/Data/, NO Response suffix, has FromData() factory
- `.reference/Api/Extensions/GetResourcesResultExtensions.cs` — Externalize() for list results

### Read if feature has API key-protected endpoints (in `.reference/`)
- `.reference/Api/Dto/Requests/GetResourceSummaryRequest.cs` — API key request (no GCID), Validate() (Internalize in Extensions)
- `.reference/Api/Dto/Responses/GetResourceSummaryResponse.cs` — Admin endpoint response
- `.reference/Api/Extensions/GetResourceSummaryExtensions.cs` — Internalize() + Externalize() for admin endpoint

### Read if feature has pagination (in `.reference/`)
- `.reference/Api/Dto/Requests/ExamplePatternsRequests.cs` — Pagination request DTOs, default values from ConfigurationProvider
- `.reference/Api/Dto/Responses/ExamplePatternsResponses.cs` — Pagination response DTOs (HasNext, NextPageToken, TotalCount)

### Read if feature has create/POST endpoints (in `.reference/`)
- `.reference/Api/Extensions/CreateResourceExtensions.cs` — Externalize() for create results

### Read if adding a dependency to Bootstrapper
- `.claude/skills/team/bootstrapper/SKILL.md` — patterns for all bootstrapper deps (mandatory + optional: STS, ServiceBus, EventHubs, Cosmos, Redis, InMemory)

## eToro-Specific Constraints
- `[Authentication]` attribute on EVERY STS-protected controller action
- `[AdminActionFilter]` for backend-to-backend endpoints — validates `X-Api-Key` header against configured secret keys
- GCID NEVER in routes — always from `Request.GetAuthenticationResult().Gcid` (STS-protected endpoints only)
- `RequestValidationException` inherits `MonitorHandledException`, returns HTTP 400
- `[SensitiveData(SensitiveDataAction.Hash)]` on sensitive response DTO properties

### API Key Authentication (Backend-to-Backend Endpoints)
- Use `[AdminActionFilter]` attribute instead of `[Authentication]` for endpoints called by backend services with API key
- Admin endpoints do NOT have GCID — caller is a service, not a user
- `AdminActionFilterAttribute` validates `X-Api-Key` header against `IConfigurationProvider.Admin.SecretKeys`
- Invalid/missing API key → `InvalidAdminSecretKeyException` → HTTP 401
- Caller service name logged to monitor context via `ApiKeyService` property
- Admin routes typically under `api/v1/{resource}` (same convention), controller has NO `[Authentication]` attribute
- Admin endpoints have `[FromRoute]`/`[FromQuery]`/`[FromBody]` parameters — no GCID extraction

### Created Response DTOs (eToro example)
```csharp
// In Dto/Data/
public class CreatedResourceItem : ResourceItem
{
    [SensitiveData(SensitiveDataAction.Hash)]
    public Guid ClientSecret { get; set; }
}

// In ApplicationDataExtensions (shared)
public static T Externalize<T>(this ResourceData data) where T : ResourceItem, new() { ... }

// In CreateResourceExtensions
var item = result.Resource.Externalize<CreatedResourceItem>();
item.ClientSecret = result.ClientSecret;
return new CreateResourceResponse { Resource = item };
```
