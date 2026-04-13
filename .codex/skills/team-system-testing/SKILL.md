---
name: "team-system-testing"
description: "eToro Infrastructure team system testing patterns using SystemTestBase, STS OAuth tokens, and environment-specific appsettings. Use when implementing system tests, SystemTestBase setup, real HTTP tests, STS token acquisition, or environment-specific configuration for the Infrastructure team."
metadata:
  short-description: "eToro Infrastructure team system testing patterns using SystemTestBase, STS OAuth tokens, and environment-specific appsettings. Use when implementing system tests, SystemTestBase setup, real HTTP tests, STS token acquisition, or environment-specific configuration for the Infrastructure team."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/system-testing/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
<!-- TEAM-SPECIFIC: This file implements the standards defined in the corresponding core/ skill using eToro Infrastructure NuGet packages. Teams using different libraries: replace this file with your library-specific implementations. -->

# eToro System Testing Patterns


## System Test Architecture

System tests run against **real deployed environments** using real HTTP calls. They are WRITTEN during implementation but NEVER run locally — only in CI/CD pipelines.

### SystemTestBootstrapper
```csharp
public class SystemTestBootstrapper : BootstrapperBase<ISystemTestConfigurationProvider, SystemTestConfigurationProvider>
{
    protected override string ApplicationName => "dor-ctyech-mvp7SystemTests";

    protected override void AddDependencies(IServiceCollection services)
    {
        services.AddRestProvider<I{Project}ApiProvider, {Project}ApiProvider>();
        services.AddRestProvider<IStsOAuthApiProvider, StsOAuthApiProvider>();
    }

    protected override async Task UseDependenciesAsync(IApplicationBuilder app)
    {
        var configProvider = (SystemTestConfigurationProvider)app.ApplicationServices
            .GetRequiredService<ISystemTestConfigurationProvider>();
        var ccm = app.ApplicationServices.GetRequiredService<ICcm>();
        configProvider.Initialize(ccm);
        await Task.Delay(TimeSpan.FromSeconds(5)); // Allow CCM to initialize
    }
}
```

### ISystemTestConfigurationProvider
```csharp
public interface ISystemTestConfigurationProvider : IConfigurationProvider
{
    string ApiBaseUrl { get; }
    int Gcid { get; }
    string StsOAuthApiBaseUrl { get; }
    string StsOAuthApiKey { get; }
    int DefaultItemId { get; }
}
```

### StsOAuthApiProvider
Used to generate real STS OAuth tokens for authenticated API calls:
```csharp
public class StsOAuthApiProvider : RestProviderBase, IStsOAuthApiProvider
{
    public async Task<CreateAccessTokenResponse> CreateAccessTokenAsync(CreateAccessTokenRequest request)
    {
        var restRequest = new RestRequest(HttpMethod.Post, $"api/v3/users/{request.Gcid}/tokens", ...)
        {
            Body = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, MediaTypeNames.Application.Json),
            Headers = new Dictionary<string, string> { ["X-Api-Key"] = _configProvider.StsOAuthApiKey }
        };
        var response = await SendRequestGetResponseAsync<CreateAccessTokenResponse>(restRequest);
        return response.Content;
    }
}
```

### TestBase (System Tests)
```csharp
[TestFixture]
[Category("SystemTests")]
public abstract class TestBase : SystemTestBase<SystemTestBootstrapper, ISystemTestConfigurationProvider, SystemTestConfigurationProvider>
{
    protected ISystemTestConfigurationProvider ConfigurationProvider;
    protected I{Project}ApiProvider {Project}ApiProvider;
    protected IStsOAuthApiProvider StsOAuthApiProvider;
    private string _cachedAccessToken;

    [OneTimeSetUp]
    public void Init()
    {
        ConfigurationProvider = GetRequiredService<ISystemTestConfigurationProvider>();
        {Project}ApiProvider = GetRequiredService<I{Project}ApiProvider>();
        StsOAuthApiProvider = GetRequiredService<IStsOAuthApiProvider>();
    }

    protected async Task<string> GetAccessTokenAsync()
    {
        if (!string.IsNullOrEmpty(_cachedAccessToken)) return _cachedAccessToken;
        var response = await StsOAuthApiProvider.CreateAccessTokenAsync(new CreateAccessTokenRequest
        {
            Gcid = ConfigurationProvider.Gcid,
            ApplicationName = "dor-ctyech-mvp7",
            AuthorizedScopeIds = new HashSet<int> { 5 },
            ExpiresInSeconds = 300
        });
        _cachedAccessToken = response.Token.Jwt;
        return _cachedAccessToken;
    }
}
```

## API Key Authentication — System Test Pattern

For endpoints protected by `[AdminActionFilter]` (API key), system tests pass a real API key from CCM configuration instead of an STS OAuth token.

### ISystemTestConfigurationProvider — Add ApiKey
```csharp
public interface ISystemTestConfigurationProvider : IConfigurationProvider
{
    string ApiBaseUrl { get; }
    int Gcid { get; }                // For STS-protected endpoints
    string StsOAuthApiBaseUrl { get; } // For STS-protected endpoints
    string StsOAuthApiKey { get; }     // For STS-protected endpoints
    string ApiKey { get; }             // For admin/API key-protected endpoints
}
```

### SystemTestConfigurationProvider — ApiKey from CCM
```csharp
public string ApiKey => _ccm.GetValue<string>("ApiKey");
```

### Test API Provider — API Key Method
```csharp
private const string ApiKeyHeaderName = "X-Api-Key";

public async Task<RestResponse<GetKycFieldsResponse>> GetKycFieldsAsync(GetKycFieldsRequest request, string apiKey)
{
    var restRequest = new RestRequest(HttpMethod.Get, $"api/v1/users/{request.Gcid}/kyc-fields", nameof(GetKycFieldsAsync))
    {
        Body = new StringContent(JsonConvert.SerializeObject(request.Body), Encoding.UTF8, MediaTypeNames.Application.Json),
        Headers = new Dictionary<string, string> { [ApiKeyHeaderName] = apiKey }
    };

    return await SendRequestGetResponseAsync<GetKycFieldsResponse>(restRequest);
}
```

### System Test Usage
```csharp
[Test]
public async Task GetKycFields_Success()
{
    var response = await ProjectApiProvider.GetKycFieldsAsync(new GetKycFieldsRequest
    {
        Gcid = ConfigurationProvider.TestUserGcid,
        Body = new() { FieldNames = new HashSet<string> { "lastName" } }
    }, ConfigurationProvider.ApiKey);  // API key from CCM, NOT STS token

    response.StatusCode.ShouldBe(HttpStatusCode.OK);
    response.Content.ShouldNotBeNull();
}
```

### Key differences from STS system tests:
- No `GetAccessTokenAsync()` needed — pass `ConfigurationProvider.ApiKey` directly
- API key stored in CCM (KeyVault) for each environment
- Same test API provider used for both component and system tests

## System Test appsettings.json Pattern

Required files in `Tests.System/` project:
- `appsettings.local.json` — Local dev (Etcd connection values)
- `appsettings.integration.json` — CI/CD INT environment
- `appsettings.staging.json` — CI/CD STG environment
- `appsettings.production.json` — CI/CD PROD environment

ALL files follow CCM-only pattern. No application config in appsettings.

## System Test Design Rules
- ONLY test full end-to-end scenarios
- Use real STS OAuth tokens via `GetAccessTokenAsync()`
- Verify response structure and integration
- Handle missing data with `Assert.Ignore()`
- DO NOT test validation (component tests cover that)
- DO NOT test non-happy-flow scenarios (e.g., 401 without token, 400 bad request) — system tests are for verifying happy-flow integration against real environments only; negative/error scenarios belong in component tests
- When operations form a natural CRUD chain, PREFER merging them into a single end-to-end lifecycle test (e.g., `Create → Get → Update → Get → Delete → Get` in one test) — avoids orphaned test data and validates the full flow. For services with independent workflows that don't chain together, multiple system tests are fine.
- DO NOT use `[Ignore]` attributes
- DO NOT run locally — CI/CD only

## Example Projects (Best Practice References)

The following production repos demonstrate these patterns in real services. When implementing, consult these repos for proven approaches:

| Repository | Relevant Patterns |
|------------|-------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | System tests, SystemTestBase, STS OAuth, real HTTP tests |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | System tests, STS OAuth, API key system test scenarios |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | System tests, STS OAuth, environment-specific configuration |

These repos are cloned to `.examples/` during team setup. AI agents MUST check example project code when the skill description alone is insufficient.

## Reference

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

- `dor-ctyech-mvp7.Tests.System/Tests/Concrete/ExamplesTests.cs` — System test class: real STS tokens, [Category("SystemTests")], full E2E scenarios
- `dor-ctyech-mvp7.Tests.System.Infrastructure/Providers/Concrete/{ServiceName}ApiProvider.cs` — System test API provider: RestProviderBase with ISystemTestConfigurationProvider
- `dor-ctyech-mvp7.Tests.System.Infrastructure/Providers/Interfaces/I{ServiceName}ApiProvider.cs` — System test provider interface
- `dor-ctyech-mvp7.Tests.System.Infrastructure/Providers/Dto/` — System test request/response DTOs
