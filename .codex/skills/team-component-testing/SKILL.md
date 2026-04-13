---
name: "team-component-testing"
description: "eToro Infrastructure team component testing patterns using ComponentTestBase, Moq, STS mocking, and mock providers. Use when implementing component tests, ComponentTestBase setup, test bootstrapper, mock providers, or STS mocking for the Infrastructure team."
metadata:
  short-description: "eToro Infrastructure team component testing patterns using ComponentTestBase, Moq, STS mocking, and mock providers. Use when implementing component tests, ComponentTestBase setup, test bootstrapper, mock providers, or STS mocking for the Infrastructure team."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/component-testing/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
<!-- TEAM-SPECIFIC: This file implements the standards defined in the corresponding core/ skill using eToro Infrastructure NuGet packages. Teams using different libraries: replace this file with your library-specific implementations. -->

# eToro Component Testing Patterns


## Component Test Architecture

### 1. Startup.cs
```csharp
public class Startup : IStartup
{
    private readonly ComponentTestBootstrapper _bootstrapper = new();

    public void ConfigureServices(IServiceCollection services)
        => _bootstrapper.ConfigureServicesAsync(services).GetAwaiter().GetResult();

    public void Configure(IApplicationBuilder app)
        => _bootstrapper.ConfigureAsync(app, null).GetAwaiter().GetResult();
}
```

### 2. ComponentTestBootstrapper
Extends the main API Bootstrapper with mocked dependencies.

**Always override (mandatory — these are always in the base Bootstrapper):**
- Override `AddCcmAsync` → `services.AddSingletonMock<ICcm>()`
- Override `AddConfigurationProvider` → `services.AddSingletonMock<IConfigurationProvider>()` + setup
- Override `RegisterMockableProviders` → `services.AddSingletonMock<I{Provider}>()`
- Override `AddLoggerAppender` → `options.AddTraceAppender()`
- Empty overrides: `AddSwagger`, `UseSwagger`, `UseCcm`

**Override only when that dep is wired in your Bootstrapper (see bootstrapper skill):**
- `AddApplicationInsights` (empty no-op) — only if Application Insights is wired
- `AddSts` + `UseStsAsync` — only if STS is wired
- `AddServiceBus` + `UseServiceBusAsync` — only if Service Bus is wired
- `AddEventHubs` + `UseEventHubsAsync` — only if Event Hubs is wired
- `AddCosmos` + `UseCosmos` — only if Cosmos DB is wired
- `AddRedis` + `UseRedisAsync` — only if Redis is wired
- `AddInMemoryCache` + `UseInMemoryCache` — only if InMemory Cache is wired

### 3. TestsBase (NOT TestBase)
```csharp
[TestFixture]
[Category("ComponentTests")]
public class TestsBase : ComponentTestBase<Startup>
{
    protected Idor-ctyech-mvp7ApiProvider dor-ctyech-mvp7ApiProvider;
    protected Mock<I{ExternalApi}ApiProvider> {ExternalApi}ApiProviderMock;

    [OneTimeSetUp]
    public void Init()
    {
        dor-ctyech-mvp7ApiProvider = new dor-ctyech-mvp7ApiProvider(
            MonitorBuilder.CreateMock(), TestClient.Client);
        {ExternalApi}ApiProviderMock = GetServiceMock<I{ExternalApi}ApiProvider>();
    }

    [SetUp]
    public new void SetUp()
    {
        {ExternalApi}ApiProviderMock.Reset();
    }
}
```

### Critical TestsBase Rules
| Correct | FORBIDDEN |
|---------|-----------|
| `TestsBase : ComponentTestBase<Startup>` | No inheritance or custom TestServer |
| `TestClient.Client` | `TestServer.CreateClient()` |
| `GetServiceMock<T>()` | `GetService<T>()` + `Mock.Get()` |
| `.Reset()` | `.Invocations.Clear()` |
| `[OneTimeSetUp] public void Init()` | `public void OneTimeSetUp()` |
| `[SetUp] public new void SetUp()` | `public virtual void SetUp()` |
| No TearDown needed | Manual Dispose |

## Test API Provider Pattern

Test API provider MUST inherit from `RestProviderBase`:
- Two constructors: `(IMonitor, string baseUrl)` and `(IMonitor, HttpClient)`
- Returns `Task<RestResponse<T>>`
- Uses `RestRequest.QueryString` for query params
- Auth header WITHOUT "Bearer" prefix

### STS Mocking — ComponentTestBootstrapper Overrides

When STS is wired in your Bootstrapper, add these overrides:
```csharp
// Required using — AddStsMock() lives here, NOT in eToro.Infrastructure.Tests.Component
using eToro.Infrastructure.Auth.Sts.DependencyInjection.Extensions;

protected override void AddSts(IServiceCollection services)
{
    services.AddStsMock();
}

protected override Task UseStsAsync(IApplicationBuilder app) => Task.CompletedTask;
```

### STS Authentication Mocking — Test Request Headers
```csharp
private static void AddMockedValidateResponseHeaderValue(RestRequest req, ValidateResponse vr)
{
    var value = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(vr)));
    req.Headers.Add(HeaderNames.Authorization, value);
    req.Headers.Add("X-STS-MOCKED-VALIDATE-RESPONSE", value);
}
```

### BuildMockAuthHeaders Helper (TestsBase)

TestsBase MUST include a `BuildMockAuthHeaders()` helper for STS-authenticated tests:
```csharp
private const int DefaultMockGcid = 12345678;

protected static ValidateResponse CreateValidateResponse(int gcid = DefaultMockGcid)
{
    return new ValidateResponse { Gcid = gcid, StatusCode = HttpStatusCode.OK };
}

protected static Dictionary<string, string> BuildMockAuthHeaders(int gcid = DefaultMockGcid)
{
    var validateResponse = CreateValidateResponse(gcid);
    var encodedResponse = Convert.ToBase64String(
        Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(validateResponse)));

    return new Dictionary<string, string>
    {
        ["Authorization"] = encodedResponse,
        ["X-STS-MOCKED-VALIDATE-RESPONSE"] = encodedResponse
    };
}
```

### Static Cache Mock Pattern (TestsBase)

When tests use a static cache, set it up in each test:
```csharp
StaticCacheRepositoryMock
    .Setup(x => x.Get<MyCache>())
    .Returns(CreateTestCache());
```

Build cache factory helpers in TestsBase for reuse:
```csharp
protected static MyCache CreateTestCache(params ItemData[] items)
{
    var itemList = items.Length > 0 ? items : [CreateDefaultItemData()];
    var itemById = itemList.ToDictionary(i => i.Id);
    return new MyCache { Items = itemList, ItemById = itemById };
}
```

## Test Class Pattern

```csharp
[TestFixture]
[Category("ComponentTests")]
public class {Feature}Tests : TestsBase
{
    [Test]
    public async Task FullScenario()
    {
        // Arrange — Setup mocks
        StaticCacheRepositoryMock
            .Setup(x => x.Get<MyCache>())
            .Returns(CreateTestCache());

        {ExternalApi}ApiProviderMock.Setup(x => x.GetDataAsync(It.IsAny<int>()))
            .ReturnsAsync(Consts.DefaultResponse);

        var request = new Get{Feature}Request(Consts.DefaultId)
        {
            ValidateResponse = CreateValidateResponse(Consts.TestGcid)
        };

        // Act — Use test API provider, NOT HttpClient
        var response = await dor-ctyech-mvp7ApiProvider.Get{Feature}Async(request);

        // Assert — Shouldly assertions
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.ShouldNotBeNull();
    }

    [Test]
    public async Task InvalidId_ReturnsBadRequest()
    {
        var request = new Get{Feature}Request(0);
        var ex = await Should.ThrowAsync<RestProviderRequestException>(
            dor-ctyech-mvp7ApiProvider.Get{Feature}Async(request));
        ex.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
```

## Assertion Library (Shouldly ONLY)

| FORBIDDEN (NUnit Assert) | REQUIRED (Shouldly) |
|--------------------------|---------------------|
| `Assert.That(result, Is.Not.Null)` | `result.ShouldNotBeNull()` |
| `Assert.AreEqual(expected, actual)` | `actual.ShouldBe(expected)` |
| `Assert.IsTrue(condition)` | `condition.ShouldBeTrue()` |
| `Assert.Throws<T>()` | `Should.Throw<T>()` |
| `Assert.ThrowsAsync<T>()` | `await Should.ThrowAsync<T>()` |

Exception: `Assert.Ignore()` is allowed (Shouldly has no equivalent).

## Coverage Requirements

For each endpoint, component tests MUST cover:
1. **Success scenarios** — happy path, correct response structure
2. **Validation scenarios** — invalid params → 400, missing required → 400
3. **Edge cases** — empty collections, pagination
4. **Mock interactions** — verify provider called with correct params

## Test Naming
| Pattern | Example |
|---------|---------|
| `FullScenario` | Happy path end-to-end |
| `{Condition}_Returns{Result}` | `InvalidItemId_ReturnsBadRequest` |
| `{Service}Fails_Returns{Result}` | `ExternalServiceFails_ReturnsPartialData` |

## Service Bus Mocking Pattern

### ComponentTestBootstrapper Override
```csharp
protected override void AddServiceBus(IServiceCollection services)
{
    var serviceBusManagerMock = services.AddSingletonMock<IServiceBusManager>();
    var serviceBusTopicClientMock = services.AddSingletonMock<IServiceBusTopicClient>();

    serviceBusManagerMock
        .Setup(x => x.GetTopicClient(It.IsAny<string>()))
        .Returns(serviceBusTopicClientMock.Object);

    serviceBusTopicClientMock
        .Setup(x => x.PublishAsync(It.IsAny<Message>(), It.IsAny<VerbosityLevel>()))
        .Returns(Task.CompletedTask);
}

protected override Task UseServiceBusAsync(IApplicationBuilder app) => Task.CompletedTask;
```

### TestsBase Fields
```csharp
protected Mock<IServiceBusTopicClient> ServiceBusTopicClientMock { get; private set; }
protected Mock<IServiceBusManager> ServiceBusManagerMock { get; private set; }
```

### Verifying Events Published
```csharp
ServiceBusTopicClientMock.Verify(x => x.PublishAsync(
    It.Is<Message>(msg => VerifyEventPayload(msg, expectedGcid, expectedId)),
    It.IsAny<VerbosityLevel>()), Times.Once);

private static bool VerifyEventPayload(Message msg, int gcid, Guid id)
{
    var json = Encoding.UTF8.GetString(msg.Body);
    var evt = JsonConvert.DeserializeObject<ExampleEvent>(json);
    return evt.Gcid == gcid && evt.ResourceId == id;
}
```

### Re-wiring After Reset
After `ServiceBusTopicClientMock.Reset()`, re-setup the wiring:
```csharp
ServiceBusManagerMock
    .Setup(x => x.GetTopicClient(It.IsAny<string>()))
    .Returns(ServiceBusTopicClientMock.Object);
```

## Event Hub Mocking Pattern

### ComponentTestBootstrapper Override
```csharp
protected override void AddEventHubs(IServiceCollection services)
{
    services.AddSingletonMock<IEventHubManager>();
    services.AddSingletonMock<IEventHubProducerClient>();
}

protected override Task UseEventHubsAsync(IApplicationBuilder app) => Task.CompletedTask;
```

### TestsBase Fields
```csharp
protected Mock<IEventHubProducerClient> EventHubProducerClientMock { get; private set; }
protected Mock<IEventHubManager> EventHubManagerMock { get; private set; }
```

### Verifying Events Published
```csharp
EventHubProducerClientMock.Verify(x => x.PublishAsync(
    It.Is<MessageData>(msg => msg.MessageId != Guid.Empty),
    It.IsAny<string>(),
    It.IsAny<CancellationToken>()), Times.Once);
```

### Re-wiring After Reset
After `EventHubProducerClientMock.Reset()`, re-setup the wiring:
```csharp
EventHubManagerMock
    .Setup(x => x.GetProducer(It.IsAny<string>()))
    .Returns(EventHubProducerClientMock.Object);
```

## Redis Cache Mocking Pattern

### ComponentTestBootstrapper Override
```csharp
protected override void AddRedis(IServiceCollection services)
{
    services.AddSingletonMock<IRedisCacheRepository<string>>();
}

protected override Task UseRedisAsync(IApplicationBuilder app) => Task.CompletedTask;
```

### TestsBase — Redis is typically tested via the cached repository mock
```csharp
protected Mock<IExampleCachedRepository> ExampleCachedRepositoryMock { get; private set; }
```

### Mocking Cached Repository
```csharp
ExampleCachedRepositoryMock.Setup(x => x.GetAsync(It.IsAny<string>()))
    .ReturnsAsync("cached-value");
```

## MSSQL Repository Mocking Pattern

MSSQL repositories use direct ADO.NET internally, but are mocked at the interface level (no special bootstrapper override needed — they're just `AddSingletonMock`).

### ComponentTestBootstrapper
```csharp
// In RegisterMockableProviders:
services.AddSingletonMock<IExampleMssqlRepository>();
```

### TestsBase Field
```csharp
protected Mock<IExampleMssqlRepository> ExampleMssqlRepositoryMock { get; private set; }
```

### Mocking Stored Procedure Results
```csharp
ExampleMssqlRepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<GetExampleRecordByIdParameters>(), It.IsAny<CancellationToken>()))
    .ReturnsAsync(new GetExampleRecordByIdResult { Id = 1, Name = "Test", IsActive = true });

ExampleMssqlRepositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
    .ReturnsAsync(new GetAllExampleRecordsResult { Records = new List<GetExampleRecordByIdResult> { new() { Id = 1, Name = "Test" } } });
```

## Cosmos DB Mocking Pattern

### ComponentTestBootstrapper Override
```csharp
protected override void AddCosmos(IServiceCollection services)
{
    services.AddSingletonMock<ICosmosProvider>();
}

protected override void UseCosmos(IApplicationBuilder app) { }
```

### TestsBase Field
```csharp
protected Mock<ICosmosProvider> CosmosProviderMock { get; private set; }
```

### Mocking Get
```csharp
CosmosProviderMock.Setup(x => x.GetAsync<ExampleDocument>(
        It.IsAny<string>(), It.IsAny<string>(), It.IsAny<PartitionKey?>(), It.IsAny<CancellationToken>()))
    .ReturnsAsync(new DocumentResponse<ExampleDocument>
    {
        Document = new ExampleDocument { Id = "123", Name = "Test" },
        RequestCharge = 1.0
    });
```

### Mocking Create
```csharp
CosmosProviderMock.Setup(x => x.CreateAsync(
        It.IsAny<string>(), It.IsAny<ExampleDocument>(), It.IsAny<PartitionKey?>(), It.IsAny<CancellationToken>()))
    .ReturnsAsync((string _, ExampleDocument doc, PartitionKey? _, CancellationToken _) =>
        new DocumentResponse<ExampleDocument> { Document = doc, RequestCharge = 1.0 });
```

### Mocking Query
```csharp
CosmosProviderMock.Setup(x => x.QueryDocumentsAsync<ExampleDocument>(
        "examples",
        "SELECT * FROM c WHERE c.createdByGcid = @gcid",
        It.IsAny<Dictionary<string, object>>(), null, null, It.IsAny<CancellationToken>()))
    .Returns(GetDocumentsAsyncEnumerable);
```

## API Key Authentication Testing Pattern

For endpoints protected by `[AdminActionFilter]` instead of `[Authentication]`:

### ComponentTestBootstrapper — Admin Config Setup
In `SetupConfigurationProvider`, mock the Admin secret keys:
```csharp
configurationProviderMock.Setup(x => x.Admin.SecretKeys)
    .Returns(new List<AdminSecretKey> { new() { Key = TestConstants.ApiKey, Service = "TestService" } });
```

### Test API Provider — API Key Method Pattern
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

### Key differences from STS-protected test methods:
- NO `AddMockedValidateResponseHeaderValue` — no STS mocking needed
- API key passed as explicit `string apiKey` parameter
- Set as `X-Api-Key` header on `RestRequest.Headers`
- `AddStsMock()` in bootstrapper still required for STS endpoints, but admin endpoints bypass STS entirely

### Test Constants
```csharp
public static class TestConstants
{
    public const string ApiKey = "TestApiKey";
}
```

### Test Class Pattern for Admin Endpoints
```csharp
[Test]
public async Task GetKycFields_Success()
{
    // Arrange — setup mocks (no STS ValidateResponse needed)
    ExternalApiProviderMock.Setup(x => x.GetDataAsync(It.IsAny<int>()))
        .ReturnsAsync(Consts.DefaultResponse);

    var request = new GetKycFieldsRequest { Gcid = TestConstants.Gcid, Body = new() { FieldNames = new HashSet<string> { "lastName" } } };

    // Act — pass API key, NOT STS token
    var response = await ProjectApiProvider.GetKycFieldsAsync(request, TestConstants.ApiKey);

    // Assert
    response.StatusCode.ShouldBe(HttpStatusCode.OK);
    response.Content.ShouldNotBeNull();
}

[Test]
public async Task GetKycFields_MissingApiKey_ReturnsUnauthorized()
{
    var request = new GetKycFieldsRequest { Gcid = TestConstants.Gcid, Body = new() { FieldNames = new HashSet<string> { "lastName" } } };

    var ex = await Should.ThrowAsync<RestProviderRequestException>(
        ProjectApiProvider.GetKycFieldsAsync(request, apiKey: ""));

    ex.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
}

[Test]
public async Task GetKycFields_InvalidApiKey_ReturnsUnauthorized()
{
    var request = new GetKycFieldsRequest { Gcid = TestConstants.Gcid, Body = new() { FieldNames = new HashSet<string> { "lastName" } } };

    var ex = await Should.ThrowAsync<RestProviderRequestException>(
        ProjectApiProvider.GetKycFieldsAsync(request, apiKey: "wrong-key"));

    ex.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
}
```

## Test Execution
```bash
# CORRECT — component tests only
dotnet test --filter "Category=ComponentTests"

# FORBIDDEN — never run system tests locally
dotnet test --filter "Category=SystemTests"
dotnet test  # includes system tests
```

## Example Projects (Best Practice References)

The following production repos demonstrate these patterns in real services. When implementing, consult these repos for proven approaches:

| Repository | Relevant Patterns |
|------------|-------------------|
| [sts-metadata-front-api](https://github.com/eToro/sts-metadata-front-api) | Component tests, bootstrapper, mocking, test API providers |
| [kyc-facade-api](https://github.com/eToro/kyc-facade-api) | Component tests, STS mocking, API key test scenarios |
| [sts-idp-api](https://github.com/eToro/sts-idp-api) | Component tests, bootstrapper, mocking |

These repos are cloned to `.examples/` during team setup. AI agents MUST check example project code when the skill description alone is insufficient.

## Reference

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

- `dor-ctyech-mvp7.Tests.Component/Bootstrap/ComponentTestBootstrapper.cs` — Service Bus, Cosmos DB, Event Hubs, Redis, MSSQL mocking overrides
- `dor-ctyech-mvp7.Tests.Component/Tests/Abstract/TestsBase.cs` — Mock fields for all dependency types, SetUp/OneTimeSetUp pattern
- `dor-ctyech-mvp7.Tests.Component/Tests/Concrete/ExamplesTests.cs` — Test class pattern: STS + API key test scenarios, Shouldly assertions, RestProviderRequestException
- `dor-ctyech-mvp7.Tests.Common.Infrastructure/Providers/Concrete/{ServiceName}ApiProvider.cs` — Test API provider: dual constructors, STS mock headers, API key header, QueryString
- `dor-ctyech-mvp7.Tests.Common.Infrastructure/Providers/Interfaces/I{ServiceName}ApiProvider.cs` — Test provider interface
- `dor-ctyech-mvp7.Tests.Common.Infrastructure/Providers/Dto/` — Test request/response DTOs
