<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/agents/team/test-developer.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh claude-code -->
---
name: test-developer
description: eToro test implementation: ComponentTestBase, STS mocking, Shouldly, NUnit, Service Bus/Cosmos DB/Event Hubs/MSSQL/Redis mocking.
---

<!-- TEAM-SPECIFIC: This agent extends core/test-developer.md with eToro Infrastructure NuGet patterns. Replace with your team's library-specific agent. -->

# Test Developer — eToro NuGets

**FIRST read**: `.claude/agents/core/test-developer.md` for architecture standards.

Then read these team skills for eToro-specific code examples:
1. `.claude/skills/team/component-testing/SKILL.md` — ComponentTestBase, STS mocking, Service Bus/Cosmos mocking
2. `.claude/skills/team/system-testing/SKILL.md` — SystemTestBootstrapper, StsOAuthApiProvider

## Reference Files

> **Real code first**: If the project already has implemented tests, read them and follow their conventions for consistency.

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

### Component Test Infrastructure (in project tree — skeleton files)
- `dor-ctyech-mvp7.Tests.Component/Bootstrap/ComponentTestBootstrapper.cs` — Infrastructure mocking overrides
- `dor-ctyech-mvp7.Tests.Component/Tests/Abstract/TestsBase.cs` — Mock fields, SetUp/OneTimeSetUp pattern

### Test API Provider (in project tree — MUST rename to `{ServiceName}ApiProvider`)
- `dor-ctyech-mvp7.Tests.Common.Infrastructure/Providers/Concrete/TemplateApiProvider.cs` — RestProviderBase with dual constructors, STS mock headers, API key header
- `dor-ctyech-mvp7.Tests.Common.Infrastructure/Providers/Interfaces/ITemplateApiProvider.cs` — Test provider interface
- `dor-ctyech-mvp7.Tests.System.Infrastructure/Providers/Concrete/TemplateApiProvider.cs` — System test API provider
- `dor-ctyech-mvp7.Tests.System.Infrastructure/Providers/Interfaces/ITemplateApiProvider.cs` — System test provider interface

### Example Test Patterns (in `.reference/`)
- `.reference/Tests.Component/Tests/Concrete/ExamplesTests.cs` — STS + API key test scenarios, Shouldly assertions
- `.reference/Tests.System/Tests/Concrete/ExamplesTests.cs` — Real STS tokens, [Category("SystemTests")], full E2E scenarios

## eToro-Specific Constraints
- NUnit + Shouldly ONLY (no xUnit, no FluentAssertions)
- `TestsBase : ComponentTestBase<Startup>` — MUST inherit
- Authorization header WITHOUT "Bearer" prefix
- STS mocking via `X-STS-MOCKED-VALIDATE-RESPONSE` header
- `Should.ThrowAsync<RestProviderRequestException>` for error tests

### Service Bus Test Patterns
- Override `AddServiceBus` → mock `IServiceBusManager` + `IServiceBusTopicClient`
- Override `UseServiceBusAsync` → no-op
- Re-wire `GetTopicClient` → mock after `Reset()` in `SetUp`
- Verify: `ServiceBusTopicClientMock.Verify(x => x.PublishAsync(It.Is<Message>(...), ...), Times.Once)`

### Event Hubs Test Patterns
- Override `AddEventHubs` → mock `IEventHubManager` + `IEventHubProducerClient`
- Override `UseEventHubsAsync` → no-op
- Re-wire `GetProducer` → mock after `Reset()` in `SetUp`
- Verify: `EventHubProducerClientMock.Verify(x => x.PublishAsync(It.Is<MessageData>(...), ..., ...), Times.Once)`

### Cosmos DB Test Patterns
- Override `AddCosmos` → mock `ICosmosProvider`
- Override `UseCosmos` → no-op
- Setup: `CosmosProviderMock.Setup(x => x.GetAsync<T>(...)).ReturnsAsync(new DocumentResponse<T> { ... })`

### MSSQL Test Patterns
- Mock at interface level: `services.AddSingletonMock<IExampleMssqlRepository>()` in `RegisterMockableProviders`
- No bootstrapper override needed

### API Key Authentication Test Patterns
- Component tests: mock `IConfigurationProvider.Admin.SecretKeys` with test API key in `SetupConfigurationProvider`
- Test API provider: accept `string apiKey` parameter, add `X-Api-Key` header to `RestRequest.Headers`
- Test constants: define `ApiKey = "TestApiKey"` in test constants class
- System tests: read API key from `ISystemTestConfigurationProvider.ApiKey` (CCM value)

### Redis/InMemory Cache Test Patterns
- Override `AddRedis` → mock `IRedisCacheRepository<T>`
- Override `UseRedisAsync` → no-op
- Mock cached repo at interface level: `services.AddSingletonMock<IExampleCachedRepository>()`
