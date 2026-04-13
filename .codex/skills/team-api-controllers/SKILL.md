---
name: "team-api-controllers"
description: "eToro Infrastructure team API controller patterns using STS authentication, RequestValidationException, and Internalize/Externalize mapping. Use when implementing controllers, request/response DTOs, RequestValidationException, request validation, or Internalize/Externalize extension methods for the Infrastructure team."
metadata:
  short-description: "eToro Infrastructure team API controller patterns using STS authentication, RequestValidationException, and Internalize/Externalize mapping. Use when implementing controllers, request/response DTOs, RequestValidationException, request validation, or Internalize/Externalize extension methods for the Infrastructure team."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/api-controllers/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
<!-- TEAM-SPECIFIC: This file implements the standards defined in the corresponding core/ skill using eToro Infrastructure NuGet packages. Teams using different libraries: replace this file with your library-specific implementations. -->

# eToro API Controller Patterns


## Controller Method Pattern

Every controller action follows this exact flow:
```csharp
[HttpGet("{itemId}")]
[Authentication]
[ProducesResponseType(typeof(ProductDetailResponse), (int)HttpStatusCode.OK)]
[ProducesResponseType((int)HttpStatusCode.BadRequest)]
public async Task<IActionResult> GetProductDetailAsync(GetProductDetailRequest request)
{
    request.Validate();
    var gcid = Request.GetAuthenticationResult().Gcid;
    var parameters = request.Internalize(gcid);
    var result = await _service.GetProductDetailAsync(parameters);
    return Ok(result.Externalize());
}
```

## Controller Naming
- Plural for collections: `OrdersController`, `UsersController`
- Singular for singletons: `ProfileController`, `ConfigurationController`
- Route: `[Route("api/v1/{resource}")]` — lowercase, kebab-case

## Request DTO Pattern

```csharp
public sealed class GetProductDetailRequest
{
    [FromRoute(Name = "itemId")]
    public int ItemId { get; set; }

    [FromQuery(Name = "includeTransactions")]
    public bool IncludeTransactions { get; set; }

    public void Validate()
    {
        if (ItemId <= 0)
            throw new RequestValidationException(
                string.Format(ErrorMessageConsts.FieldMustBePositiveFormat, nameof(ItemId)),
                ErrorCode.ItemIdMustBePositive);
    }
}
```

### POST Request with Body
Parent request validates `Body != null`, then **delegates to `Body.Validate()`** for field-level validation. NEVER validate body fields inline in the parent.
```csharp
public sealed class CreateOrderRequest
{
    [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
    public CreateOrderRequestBody Body { get; set; }

    public void Validate()
    {
        if (Body == null)
            throw new RequestValidationException(
                ErrorMessageConsts.RequestBodyIsRequired,
                ErrorCode.RequestBodyRequired);

        Body.Validate();
    }
}

public sealed class CreateOrderRequestBody
{
    public string Name { get; set; }
    public string Description { get; set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new RequestValidationException(
                string.Format(ErrorMessageConsts.FieldIsRequiredFormat, nameof(Name)),
                ErrorCode.NameRequired);

        if (Name.Length > FieldsMaxLength.Name)
            throw new RequestValidationException(
                string.Format(ErrorMessageConsts.FieldMaxLengthFormat, nameof(Name)),
                ErrorCode.NameExceededMaximumLength);
    }
}
```

### Parameterless GET Endpoints
No request DTO — create parameters directly:
```csharp
[HttpGet]
[Authentication]
public async Task<IActionResult> GetOrdersAsync()
{
    var authResult = Request.GetAuthenticationResult();
    var parameters = new GetOrdersParameters { AuthorizationToken = authResult.AccessToken };
    var result = await _service.GetOrdersAsync(parameters);
    return Ok(result.Externalize());
}
```

## Extension Methods

**RequestExtensions.cs** (`Api/Extensions/`):
```csharp
public static GetProductDetailParameters Internalize(this GetProductDetailRequest request, int gcid)
    => new(request.ItemId, gcid, request.Currency);
```

**ResultExtensions.cs** (`Api/Extensions/`):
```csharp
public static ProductDetailResponse Externalize(this GetProductDetailResult result)
    => new(result);
```

## Request Validation Error Pattern

### Required Files (ALL in Api layer — NOT Domain):
1. `ErrorCode` enum — `Api/Enumerations/ErrorCode.cs`
2. `ErrorMessageConsts` — `Api/Constants/ErrorMessageConsts.cs`
3. `FieldsMaxLength` — `Api/Constants/FieldsMaxLength.cs`
4. `RequestValidationException` — `Api/Exceptions/RequestValidationException.cs`

**CRITICAL**: `ErrorCode`, `ErrorMessageConsts`, and `FieldsMaxLength` belong in the **Api layer**, NOT in Domain.

### ErrorCode Convention:
- Plain enum names WITHOUT numeric values
- Naming: `{FieldName}{Condition}` — e.g., `RequestBodyRequired`, `NameExceededMaximumLength`, `GcidLessThanMinimum`
```csharp
public enum ErrorCode
{
    RequestBodyRequired,
    NameRequired,
    NameExceededMaximumLength,
    InvalidDirection
}
```

### FieldsMaxLength:
```csharp
public static class FieldsMaxLength
{
    public const int Name = 200;
    public const int ClientId = 300;
}
```

### RequestValidationException:
```csharp
public class RequestValidationException : MonitorHandledException
{
    public RequestValidationException(string message, ErrorCode errorCode)
        : base(message, HttpStatusCode.BadRequest, errorCode.ToString(), logLevel: Level.Warn) { }
}
```

### Validation Example — Parent Request with Body:
```csharp
// Parent request: only null-check Body, then delegate
public void Validate()
{
    if (Body == null)
        throw new RequestValidationException(
            ErrorMessageConsts.RequestBodyIsRequired,
            ErrorCode.RequestBodyRequired);

    Body.Validate();
}
```

### Validation Example — Body class (field-level):
```csharp
// Body owns its own field validation
public void Validate()
{
    if (string.IsNullOrWhiteSpace(Name))
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.FieldIsRequiredFormat, nameof(Name)),
            ErrorCode.NameRequired);

    if (Name.Length > FieldsMaxLength.Name)
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.FieldMaxLengthFormat, nameof(Name)),
            ErrorCode.NameExceededMaximumLength);
}
```

### Rules:
- **Body validation MUST be delegated**: parent `Validate()` checks `Body != null` then calls `Body.Validate()`. NEVER validate body fields inline in the parent (e.g., `Body.Name`, `Body.Description`).
- Use `ErrorMessageConsts` format strings (NOT hard-coded messages)
- Use `nameof(PropertyName)` in format strings
- Use `FieldsMaxLength` constants for string length validation (NOT magic numbers)
- No braces for single-line if-throw statements
- `RequestValidationException` returns HTTP 400

### GUID Validation Pattern
When a route parameter is a GUID, use `Guid` type with `Guid.Empty` check:
```csharp
[FromRoute(Name = "clientId")]
public Guid ClientId { get; set; }

public void Validate()
{
    if (ClientId == Guid.Empty)
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.InvalidGuid, nameof(ClientId)),
            ErrorCode.ClientIdInvalidGuid);
}
```

### Enum String Validation (MANDATORY pattern)
When a request accepts a string that maps to a domain enum, ALWAYS use `Enum.TryParse` + `Enum.IsDefined`. NEVER hardcode individual string comparisons.
```csharp
public void Validate()
{
    if (string.IsNullOrWhiteSpace(Direction) ||
        !Enum.TryParse<AlertDirection>(Direction, true, out var direction) ||
        !Enum.IsDefined(typeof(AlertDirection), direction))
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.FieldMustBeValidFormat, nameof(Direction)),
            ErrorCode.InvalidDirection);
}
```
**NEVER** do this:
```csharp
// WRONG — hardcoded string comparisons do not scale and break when enum values change
if (!string.Equals(Direction, "Above", StringComparison.OrdinalIgnoreCase) &&
    !string.Equals(Direction, "Below", StringComparison.OrdinalIgnoreCase))
```

## Request Default Values

Defaults MUST come from `ConfigurationProvider`, NOT hardcoded:
- Add properties to `IFeature` interface
- Implement in `Feature` class via CCM
- Apply defaults in Application service `Normalize*()` method
- Request DTOs have NO default values

## Binding Attributes

- `[FromRoute]`, `[FromQuery]` on DTO properties (NOT method parameters)
- `[FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]` on Body property
- Never `[FromQuery]` or `[FromBody]` on the method parameter itself

## GCID Rule
GCID NEVER in routes or query params. Always from `Request.GetAuthenticationResult().Gcid` (STS-protected endpoints only). API key endpoints do NOT have GCID — the caller is a backend service, not a user.

## API Key Authentication Pattern (Backend-to-Backend Endpoints)

For endpoints called by backend services that authenticate with an API key instead of an STS client token, use `[AdminActionFilter]` instead of `[Authentication]`.

### AdminActionFilterAttribute
```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
public class AdminActionFilterAttribute : ActionFilterAttribute
{
    private const string ApiKeyHeaderName = "X-Api-Key";

    private static IConfigurationProvider _configurationProvider;
    private static IMonitor _monitor;

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        _configurationProvider ??= context.HttpContext.RequestServices.GetRequiredService<IConfigurationProvider>();
        _monitor ??= context.HttpContext.RequestServices.GetRequiredService<IMonitor>();

        if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKeyHeaderValues) || !apiKeyHeaderValues.Any())
            throw new InvalidAdminSecretKeyException();

        var secret = _configurationProvider.Admin.SecretKeys.FirstOrDefault(x => x.Key == apiKeyHeaderValues.FirstOrDefault());

        if (secret == null)
            throw new InvalidAdminSecretKeyException();

        _monitor.Context.TrySetProperty("ApiKeyService", secret.Service);

        await next();
    }
}
```

### InvalidAdminSecretKeyException
```csharp
public class InvalidAdminSecretKeyException : MonitorHandledException
{
    public InvalidAdminSecretKeyException()
        : base(HttpStatusCode.Unauthorized.ToString(), HttpStatusCode.Unauthorized,
               HttpStatusCode.Unauthorized.ToString(), logLevel: Level.Warn) { }
}
```

### Controller using API Key
```csharp
[Route("api/v1/users/{gcid}")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("kyc-fields")]
    [AdminActionFilter]
    public async Task<IActionResult> GetKycFields(GetKycFieldsRequest request)
    {
        request.Validate();
        var result = await _userService.GetKycFieldsAsync(request.Internalize());
        return Ok(result.Externalize());
    }
}
```

### Key differences from STS-protected endpoints:
- `[AdminActionFilter]` instead of `[Authentication]`
- No `Request.GetAuthenticationResult().Gcid` — GCID may come from route/query if needed
- No `authorizationToken` forwarding pattern
- `Internalize()` does NOT receive a GCID parameter (unless GCID is in the route)

### File Organization
```
dor-ctyech-mvp7.Api/
├── ActionFilters/Admin/    # AdminActionFilterAttribute
├── Exceptions/             # InvalidAdminSecretKeyException (alongside RequestValidationException)
```

## Collection Validation Patterns

When a body contains a list/collection field, validate comprehensively:
```csharp
public void Validate()
{
    if (Items == null || Items.Count == 0)
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.EmptyCollection, nameof(Items)),
            ErrorCode.ItemsRequired);

    if (Items.Any(i => i.Id <= 0))
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.FieldMustBePositiveFormat, nameof(ScopeItem.Id)),
            ErrorCode.ItemIdMustBePositive);

    if (Items.Select(i => i.Id).Distinct().Count() != Items.Count)
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.DuplicateCollectionItemsFormat, nameof(Items)),
            ErrorCode.ItemIdsDuplicateItems);
}
```

## Update (PUT) Endpoint — "At Least One Field" Pattern

For PUT endpoints where all body fields are optional but at least one must be provided:
```csharp
public void Validate()
{
    if (Name == null && Description == null && Url == null)
        throw new RequestValidationException(
            ErrorMessageConsts.AtLeastOneFieldRequired,
            ErrorCode.AtLeastOneFieldRequired);

    if (Name != null && string.IsNullOrWhiteSpace(Name))
        throw new RequestValidationException(
            string.Format(ErrorMessageConsts.FieldMustNotBeEmptyFormat, nameof(Name)),
            ErrorCode.NameRequired);
}
```

## DELETE Endpoint Pattern

DELETE returns `NoContent()` (204). No response body.
```csharp
[HttpDelete("{resourceId}")]
[Authentication]
[ProducesResponseType((int)HttpStatusCode.NoContent)]
[ProducesResponseType((int)HttpStatusCode.NotFound)]
public async Task<IActionResult> DeleteResource(DeleteResourceRequest request)
{
    request.Validate();
    var gcid = Request.GetAuthenticationResult().Gcid;
    var parameters = request.Internalize(gcid);
    await _service.DeleteResourceAsync(parameters);
    return NoContent();
}
```

## Namespace Alias Pattern

When both API and Infrastructure layers have DTOs with the same name (e.g., `CreateApplicationRequest`), use namespace aliases:
```csharp
using ApiRequests = MyProject.Api.Dto.Requests;
using ProviderRequests = MyProject.Infrastructure.Providers.Dto.Requests.StsMetadata;
```

## ExternalizeAll() — Collection Extension Pattern

When converting a list of application-layer items to API-layer items, create an `ExternalizeAll()` extension:
```csharp
public static IReadOnlyList<ResourceItem> ExternalizeAll(this IEnumerable<ResourceData> items)
    => items.Select(ResourceItem.FromData).ToList();
```

## Static Cache Loader Jobs
Refresh interval from `IConfigurationProvider.Service.{Feature}MetadataCacheRefreshIntervalSeconds` (NOT hardcoded).

## File Organization
```
dor-ctyech-mvp7.Api/
├── Controllers/          # Thin controllers
├── Dto/Requests/         # Request DTOs with Validate()
├── Dto/Requests/Body/    # Request body classes with their own Validate()
├── Dto/Responses/        # Top-level response DTOs ONLY
├── Dto/Data/             # Nested complex objects used within responses (NOT suffixed with Response)
├── Extensions/           # Internalize/Externalize
├── Constants/            # ErrorMessageConsts, FieldsMaxLength
├── Enumerations/         # ErrorCode enum (NOT in Domain)
└── Exceptions/           # RequestValidationException
```

## Authentication Decision Guide

| Caller Type | Attribute | Header | GCID Source |
|-------------|-----------|--------|-------------|
| Client app (user) | `[Authentication]` | `Authorization` (STS token) | `Request.GetAuthenticationResult().Gcid` |
| Backend service | `[AdminActionFilter]` | `X-Api-Key` | Route/query param (if needed) |

A single controller CAN mix both patterns — some actions with `[Authentication]`, others with `[AdminActionFilter]`.

## Example Projects (Best Practice References)

The following production repos demonstrate these patterns in real services. When implementing, consult these repos for proven approaches:

| Repository | Relevant Patterns |
|------------|-------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | Controllers, DTOs, validation, STS auth, Internalize/Externalize |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | Controllers, DTOs, validation, STS auth, API key endpoints |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | Controllers, DTOs, validation, STS auth |

These repos are cloned to `.examples/` during team setup. AI agents MUST check example project code when the skill description alone is insufficient.

## Reference

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

- `dor-ctyech-mvp7.Api/Enumerations/ErrorCode.cs` — ErrorCode enum: plain names, {FieldName}{Condition} naming, NO numeric values
- `dor-ctyech-mvp7.Api/Constants/ErrorMessageConsts.cs` — Reusable error message format strings
- `dor-ctyech-mvp7.Api/Constants/FieldsMaxLength.cs` — Max length constants for string field validation
- `dor-ctyech-mvp7.Api/Controllers/ExamplesController.cs` — Full controller with STS + API key endpoints, CRUD, pagination
- `dor-ctyech-mvp7.Api/Dto/Requests/GetResourceDetailRequest.cs` — STS request with [FromRoute], [FromQuery], Validate(), Internalize()
- `dor-ctyech-mvp7.Api/Dto/Requests/GetResourceSummaryRequest.cs` — API key request (no GCID), Validate(), Internalize()
- `dor-ctyech-mvp7.Api/Dto/Requests/ExamplePatternsRequests.cs` — Pagination request DTOs with ConfigurationProvider defaults
- `dor-ctyech-mvp7.Api/Dto/Responses/ExamplePatternsResponses.cs` — Pagination response DTOs (HasNext, NextPageToken)
- `dor-ctyech-mvp7.Api/Extensions/GetResourcesResultExtensions.cs` — Externalize() extension method pattern
- `dor-ctyech-mvp7.Api/Extensions/GetResourceSummaryResultExtensions.cs` — Externalize() for admin endpoint
