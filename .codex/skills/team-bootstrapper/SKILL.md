---
name: "team-bootstrapper"
description: "Patterns for wiring dependencies in Bootstrapper.cs — both mandatory (always needed) and optional (STS, Service Bus publisher, Event Hubs producer, Cosmos DB, Redis, InMemory cache). Use when a developer asks to add a new dependency to the API bootstrapper."
metadata:
  short-description: "Patterns for wiring dependencies in Bootstrapper.cs — both mandatory (always needed) and optional (STS, Service Bus publisher, Event Hubs producer, Cosmos DB, Redis, InMemory cache). Use when a developer asks to add a new dependency to the API bootstrapper."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/team/bootstrapper/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
# Bootstrapper Dependencies — eToro Infrastructure API

## Overview

`Bootstrapper.cs` is the composition root of the API service. It wires infrastructure into the ASP.NET Core pipeline.

The Bootstrapper already contains all **mandatory** dependencies. This skill provides patterns for adding **optional** dependencies when your service needs them.

**How to use:** Override the relevant method(s) in your own `Bootstrapper` subclass (or add the pattern directly). Copy only what you need.

---

## Mandatory Dependencies (already wired — do not re-add)

```csharp
// In ConfigureServicesAsync:
_logger = services.AddLogger();
var ccm = await AddCcmAsync(services);           // CCM (Etcd + KeyVault)
_configurationProvider = AddConfigurationProvider(services, ccm);
services.ConfigureLogger(options =>             // Structured logging — ALL four options are mandatory
{
    AddLoggerAppender(options);                 // console appender (overridable)

    options.SetLevelAccessor(() => _configurationProvider.Monitoring.LoggerLevel);
    options.SetSensitivePropertiesAccessor(() => _configurationProvider.Monitoring.SensitiveProperties);
    options.ConfigureJsonSerializer(jsonSerializerOptions =>
    {
        jsonSerializerOptions.EnumConverterConfiguration.EnableStringEnumConverterAccessor = () => _configurationProvider.Monitoring.EnableStringEnumConverter;
        jsonSerializerOptions.EnumConverterConfiguration.EnumNamesToExcludeFromStringEnumConverterAccessor = () => _configurationProvider.Monitoring.EnumNamesToExcludeFromStringEnumConverter;
    });
});
// WARNING: Omitting ConfigureJsonSerializer causes MetadataAccessor DNS resolution errors in containers.
AddApplicationInsights(services);               // App Insights (guarded by InstrumentationKey check)
services.AddCustomMetrics();                     // StatsD metrics
services.AddMvcMonitor(...).AddNewtonsoftJson(); // HTTP monitoring + JSON

// In ConfigureAsync:
app.UseCustomMetrics(...);  // Metrics middleware
app.UseMvcMonitor(...);     // Request logging, exception handling, health endpoints
UseCcm(app);                // CCM middleware
```

---

## Optional Dependencies — Add When Needed

### Application Insights

Use when your service reports telemetry to Azure Application Insights.

```csharp
// usings:
using Microsoft.ApplicationInsights.DependencyCollector;

// In ConfigureServicesAsync — add after services.ConfigureLogger(...):
protected virtual void AddApplicationInsights(IServiceCollection services)
{
    if (!string.IsNullOrWhiteSpace(_configurationProvider.ApplicationInsights.InstrumentationKey))
    {
#pragma warning disable CS0618 // Type or member is obsolete
        services.AddApplicationInsightsTelemetry(_configurationProvider.ApplicationInsights.InstrumentationKey);
#pragma warning restore CS0618 // Type or member is obsolete
        services.ConfigureTelemetryModule<DependencyTrackingTelemetryModule>((module, _) => { module.EnableAzureSdkTelemetryListener = false; });
    }
}
```

Required `IConfigurationProvider` sections: `ApplicationInsights` (InstrumentationKey).

> Note: `IApplicationInsights` is already part of the base `IConfigurationProvider` interface — no new interface section needed. Just ensure the CCM key `ApplicationInsights_InstrumentationKey` is configured in KeyVault.

---

### STS Authentication

Use when your API validates STS tokens on client-facing endpoints.

```csharp
// usings:
using eToro.Infrastructure.Auth.Sts.DependencyInjection.Extensions;

// In ConfigureServicesAsync — add after AddApplicationInsights:
protected virtual void AddSts(IServiceCollection services)
{
    services.AddSts();
}

// In ConfigureAsync — add after UseCcm:
protected virtual async Task UseStsAsync(IApplicationBuilder app)
{
    await app.UseStsAsync(options =>
    {
        options.SetApplicationName(_configurationProvider.Monitoring.ApplicationName);

        options.ConfigureRevocationEvents(stsRevocationEventsOptions =>
        {
#pragma warning disable CS0618
            stsRevocationEventsOptions.ServiceBusConnectionStringAccessor =
                () => _configurationProvider.StsRevocationEventsServiceBus.ConnectionString;
#pragma warning restore CS0618
        });

        options.ConfigureValidationApiProvider(stsValidationApiProviderOptions =>
        {
            stsValidationApiProviderOptions.ValidationApiProviderUrlAccessor =
                () => _configurationProvider.StsValidationApi.BaseUrl;
            stsValidationApiProviderOptions.TimeoutInMsAccessor =
                () => _configurationProvider.StsValidationApi.TimeoutInMs;
        });

        options.ConfigureRevocationApiProvider(stsRevocationApiProviderOptions =>
        {
            stsRevocationApiProviderOptions.RevocationApiUrlAccessor =
                () => _configurationProvider.StsRevocationApi.BaseUrl;
        });

        options.ConfigureMetadataApiProvider(stsMetadataApiProviderOptions =>
        {
            stsMetadataApiProviderOptions.MetadataApiProviderUrlAccessor =
                () => _configurationProvider.StsMetadataApi.BaseUrl;
            stsMetadataApiProviderOptions.TimeoutInMsAccessor =
                () => _configurationProvider.StsMetadataApi.TimeoutInMs;
        });
    });
}
```

Required `IConfigurationProvider` sections: `StsRevocationEventsServiceBus`, `StsValidationApi`, `StsRevocationApi`, `StsMetadataApi`.

---

### Service Bus (Publisher)

Use when your API publishes events to a Service Bus topic.

```csharp
// usings:
using Azure.Messaging.ServiceBus;
using eToro.Infrastructure.Messaging.ServiceBus.DependencyInjection.Extensions;
using eToro.Infrastructure.Messaging.ServiceBus.Extensions;

// In ConfigureServicesAsync:
protected virtual void AddServiceBus(IServiceCollection services) => services.AddServiceBus();

// In ConfigureAsync — add after UseCcm:
protected virtual async Task UseServiceBusAsync(IApplicationBuilder app)
{
    await app.UseServiceBusAsync(options =>
    {
        options.AddTopicClient(topicClientOptions =>
        {
            var topicName = _configurationProvider.ServiceBus.TopicName;

            topicClientOptions.SetRetryOptions(new ServiceBusRetryOptions
            {
                MaxRetries = _configurationProvider.ServiceBus.RetryMaxAttempts,
                Delay = TimeSpan.FromMilliseconds(_configurationProvider.ServiceBus.RetryIntervalDelayInMs),
                MaxDelay = TimeSpan.FromMilliseconds(_configurationProvider.ServiceBus.RetryIntervalMaxDelayInMs),
                Mode = ServiceBusRetryMode.Exponential
            });

            topicClientOptions.SetName($"{_configurationProvider.ServiceBus.ClientNamePrefix}:{topicName}");
            topicClientOptions.SetTopicName(topicName);
#pragma warning disable CS0618
            topicClientOptions.SetConnectionStringAccessor(() => _configurationProvider.ServiceBus.ConnectionString);
#pragma warning restore CS0618
            topicClientOptions.ConfigureCreateTopicIfNotExists(createTopicIfNotExistsOptions =>
            {
                createTopicIfNotExistsOptions.PeriodicCheckExistence = true;
                createTopicIfNotExistsOptions.ConfigureCreateTopicOptions(createTopicOptions =>
                {
                    createTopicOptions.MaxSizeInMegabytes = _configurationProvider.ServiceBus.TopicMaxSizeInMb;
                });
            });
            topicClientOptions.ConfigurePublisher();
        });
    });
}
```

Required `IConfigurationProvider` sections: `ServiceBus` (TopicName, ClientNamePrefix, ConnectionString, RetryMaxAttempts, RetryIntervalDelayInMs, RetryIntervalMaxDelayInMs, TopicMaxSizeInMb).

---

### Event Hubs (Producer)

Use when your API publishes events to an Event Hub.

```csharp
// usings:
using Azure.Identity;
using Azure.Messaging.EventHubs;
using eToro.Infrastructure.Messaging.EventHubs.DependencyInjection.Extensions;
using eToro.Infrastructure.Messaging.EventHubs.Extensions;

// In ConfigureServicesAsync:
protected virtual void AddEventHubs(IServiceCollection services) => services.AddEventHubs();

// In ConfigureAsync — add after UseCcm:
protected virtual async Task UseEventHubsAsync(IApplicationBuilder app)
{
    await app.UseEventHubsAsync(options =>
    {
        options.AddProducerClient(producerOptions =>
        {
            producerOptions.SetClientName(_configurationProvider.EventHub.ProducerName);
            producerOptions.SetCredential(new DefaultAzureCredential());
            producerOptions.SetFullyQualifiedNamespace(_configurationProvider.EventHub.FullyQualifiedNamespace);
            producerOptions.SetEventHubName(_configurationProvider.EventHub.EventHubName);
            producerOptions.ConfigureProducer(producerClientOptions =>
            {
                producerClientOptions.RetryOptions = new EventHubsRetryOptions
                {
                    Mode = EventHubsRetryMode.Exponential,
                    MaximumRetries = _configurationProvider.EventHub.RetryOptionMaximumRetries,
                    Delay = TimeSpan.FromSeconds(_configurationProvider.EventHub.RetryOptionDelayInSeconds)
                };
            });
        });
    });
}
```

Required `IConfigurationProvider` sections: `EventHub` (ProducerName, FullyQualifiedNamespace, EventHubName, RetryOptionMaximumRetries, RetryOptionDelayInSeconds).

---

### Cosmos DB

Use when your API reads from or writes to Cosmos DB.

```csharp
// usings:
using eToro.Infrastructure.Providers.DocumentDb.Cosmos.DependencyInjection.Extensions;

// In ConfigureServicesAsync:
protected virtual void AddCosmos(IServiceCollection services) => services.AddCosmos();

// In ConfigureAsync — add after UseCcm:
protected virtual void UseCosmos(IApplicationBuilder app)
{
    app.UseCosmos(options =>
    {
        options.SetUrlAccessor(() => _configurationProvider.DocumentDb.Url);
        options.SetRequestTimeoutAccessor(() => TimeSpan.FromMilliseconds(_configurationProvider.DocumentDb.TimeoutInMs));
        options.SetDbId(_configurationProvider.DocumentDb.DbId);
        options.SetAccessKeyAccessor(() => _configurationProvider.DocumentDb.PrimaryKey);
        options.SetApplicationRegion(_configurationProvider.DocumentDb.Region);
    });
}
```

Required `IConfigurationProvider` sections: `DocumentDb` (Url, TimeoutInMs, DbId, PrimaryKey, Region).

---

### Redis Cache

Use when your API needs a distributed Redis cache.

```csharp
// usings:
using eToro.Infrastructure.Caching.Redis.DependencyInjection.Extensions;

// In ConfigureServicesAsync — replace T with your cache entity type:
protected virtual void AddRedis(IServiceCollection services) => services.AddRedisCache<string>();

// In ConfigureAsync — add after UseCcm:
protected virtual async Task UseRedisAsync(IApplicationBuilder app)
{
    await app.UseRedisCacheAsync<string>(options =>
    {
        options.SetCacheName(_configurationProvider.Redis.CacheName);
        options.SetConnectionStringAccessor(() => _configurationProvider.Redis.ConnectionString);
        options.SetDatabaseNumberAccessor(() => _configurationProvider.Redis.DatabaseNumber);

        options.Configure(o =>
        {
            o.ConnectTimeoutAccessor = () => _configurationProvider.Redis.ConnectTimeout;
            o.AsyncTimeoutAccessor = () => _configurationProvider.Redis.AsyncTimeout;
        });
    });
}
```

Required `IConfigurationProvider` sections: `Redis` (CacheName, ConnectionString, DatabaseNumber, ConnectTimeout, AsyncTimeout).

---

### InMemory Cache

Use when your API needs a local in-process cache.

```csharp
// usings:
using eToro.Infrastructure.Caching.InMemory.DependencyInjection.Extensions;

// In ConfigureServicesAsync — replace T with your cache entity type:
protected virtual void AddInMemoryCache(IServiceCollection services) => services.AddInMemoryCache<string>();

// In ConfigureAsync — add after UseCcm:
protected virtual void UseInMemoryCache(IApplicationBuilder app)
{
    app.UseInMemoryCache<string>(options =>
    {
        options.SetCacheName(_configurationProvider.InMemoryCache.CacheName);
        options.SetCacheMaxSizeInMb(_configurationProvider.InMemoryCache.MaxSizeInMb);
        options.SetCacheMaxItemsAccessor(() => _configurationProvider.InMemoryCache.MaxItemsCount);
    });
}
```

Required `IConfigurationProvider` sections: `InMemoryCache` (CacheName, MaxSizeInMb, MaxItemsCount).

---

## Wiring Checklist

When adding an optional dependency:

1. Add the `Add*` call in `ConfigureServicesAsync` (after `AddApplicationInsights`)
2. Add the `Use*` call in `ConfigureAsync` (after `UseCcm`)
3. Add required `IConfigurationProvider` nested interface and class sections
4. Add the CCM key constants to `ConfigurationProvider`
5. Add `using` directives for the new NuGet packages
6. Add the NuGet package to `.csproj` — see `infra-nugets` MCP for the correct version
