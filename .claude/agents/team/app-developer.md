<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/agents/team/app-developer.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh claude-code -->
---
name: app-developer
description: eToro Application layer implementation: MonitorWrapper, Service Bus/Event Hubs publishing, StaticCacheLoaderJob, MonitorHandledException.
---

<!-- TEAM-SPECIFIC: This agent extends core/app-developer.md with eToro Infrastructure NuGet patterns. Replace with your team's library-specific agent. -->

# Application Developer — eToro NuGets

**FIRST read**: `.claude/agents/core/app-developer.md` for architecture standards.

Then read these team skills for eToro-specific code examples:
1. `.claude/skills/team/monitoring-logging/SKILL.md` — IMonitorWrapper, SensitiveData, eToro logging

## MCP Resources
Consult `infra-nugets` MCP server for NuGet documentation:
- `infrastructure-monitoring-nuget` — MonitorWrapper, MonitorHandledException
- `infrastructure-logging-nuget` — Structured logging, SensitiveData
- `infrastructure-messaging-servicebus-nuget` — IServiceBusManager, topic/queue clients, Message publishing
- `infrastructure-messaging-event-hubs-nuget` — IEventHubManager, producer clients, MessageData publishing
- `infrastructure-static-caching-nuget` — StaticCacheLoaderJob, IStaticCacheRepository

## Reference Files

**IMPORTANT**: Only read reference files relevant to your task. Skip groups that don't apply.

> **Real code first**: If the project already has implemented code for a pattern (e.g., an existing service, cache job, or event publisher), read it and follow its conventions for consistency. Real project code takes priority over `.reference/` examples.

> **Discovery**: `dor-ctyech-mvp7` is a placeholder. Discover actual project names by scanning `*.csproj` files in the repository root.

### ALWAYS read — Service pattern (in `.reference/`)
- `.reference/Application/Services/Concrete/ExamplesService.cs` — MonitorWrapper constructor, ExecuteActionAsync wrapping, CRUD + pagination service methods
- `.reference/Application/Services/Interfaces/IExamplesService.cs` — Service interface with XML docs, region grouping
- `.reference/Application/Exceptions/ResourceNotFoundException.cs` — MonitorHandledException with HTTP status code
- `.reference/Application/Dto/Parameters/` — Application parameter DTOs (service input)
- `.reference/Application/Dto/Results/` — Application result DTOs (service output)
- `.reference/Application/Dto/Data/ResourceData.cs` — Shared data object
- `.reference/Domain/Enumerations/ResourceStatus.cs` — Domain enumeration

### Read if feature publishes to Service Bus (in `.reference/`)
- `.reference/Application/Events/Concrete/ExampleEventsService.cs` — Service Bus publishing via IServiceBusManager
- `.reference/Application/Events/Interfaces/IExampleEventsService.cs` — Event service interface
- `.reference/Application/Dto/Events/ExampleEvent.cs` — Event DTO structure

### Read if feature publishes to Event Hubs (in `.reference/`)
- `.reference/Application/Events/Concrete/ExampleEventHubService.cs` — Event Hub publishing via IEventHubManager
- `.reference/Application/Events/Interfaces/IExampleEventHubService.cs` — Event Hub service interface

### Read if feature uses static cache (in `.reference/`)
- `.reference/Application/Cache/ExampleMetadataCache.cs` — Static cache record type with primary key + reverse-index dictionaries
- `.reference/Application/Jobs/Concrete/ExampleMetadataCacheLoaderJob.cs` — StaticCacheLoaderJob pattern with reverse-index building

### Read if feature has pagination (in `.reference/`)
- `.reference/Application/Dto/ExamplePatternsDto.cs` — Pagination DTOs (cursor + offset patterns)

## eToro-Specific Constraints
- `IMonitor monitor` MUST be the LAST constructor parameter
- Store as `IMonitorWrapper _monitorWrapper` (NOT `IMonitor _monitor`)
- Constructor: `_monitorWrapper = new MonitorWrapper(monitor, ComponentType.Service, nameof({Feature}Service))`
- For event services: use `ComponentType.MessageHandler` instead of `ComponentType.Service`
- Application exceptions MUST inherit `MonitorHandledException` (NOT `Exception` directly)
- Static cache startup in `PostInitializeAsync`: `await app.ApplicationServices.UseStaticCacheLoaderJobsAsync()`

### MonitorWrapper ExecuteAction — Sync vs Async
**Synchronous** — cache reads, in-memory lookups (no await):
```csharp
public GetResourceResult GetResource(GetResourceParameters parameters)
{
    return _monitorWrapper.ExecuteAction(
        monitorData =>
        {
            var cache = _staticCacheRepository.Get<MyCache>();
            var item = cache.ItemById[parameters.ResourceId];
            monitorData.Logs.ResourceId = parameters.ResourceId;
            return new GetResourceResult { Resource = item };
        },
        new { parameters.ResourceId },
        catchExceptions: false);
}
```

**Asynchronous** — provider calls, database queries (has await):
```csharp
public async Task<CreateResourceResult> CreateResourceAsync(CreateResourceParameters parameters)
{
    return await _monitorWrapper.ExecuteActionAsync(
        async monitorData =>
        {
            var response = await _provider.CreateAsync(request);
            monitorData.Logs.CreatedResourceId = response.ResourceId;
            return new CreateResourceResult { Resource = response };
        },
        new { parameters.Name },
        catchExceptions: false);
}
```

### Service Bus Publishing Pattern
```csharp
var message = new Message(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(eventData)));
var clientTopicName = $"{_configurationProvider.{Feature}ServiceBus.ClientNamePrefix}:{topicName}";
await _serviceBusManager.GetTopicClient(clientTopicName).PublishAsync(message);
```

### Event Hub Publishing Pattern
```csharp
var messageData = new MessageData { MessageId = Guid.NewGuid(), Body = eventData };
var producer = _eventHubManager.GetProducer(_configurationProvider.{Feature}EventHub.ProducerName);
await producer.PublishAsync(messageData);
```
