using System;
using System.Collections.Generic;
using eToro.Infrastructure.CentralConfigurationManager.Events;
using eToro.Infrastructure.Logging.Entities;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Enumerations;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Interfaces
{
    /// <summary>
    /// Configuration provider interface - provides access to all configuration sections.
    /// TODO: Add additional API configuration interfaces as needed.
    /// </summary>
    public interface IConfigurationProvider
    {
        /// <summary>
        /// Monitoring configuration (logging, metrics, etc.)
        /// </summary>
        IMonitoring Monitoring { get; }

        /// <summary>
        /// Application Insights configuration.
        /// </summary>
        IApplicationInsights ApplicationInsights { get; }

        /// <summary>
        /// Feature flags and toggles.
        /// </summary>
        IFeature Feature { get; }

        /// <summary>
        /// STS Validation API configuration.
        /// </summary>
        IStsValidationApi StsValidationApi { get; }

        /// <summary>
        /// STS Metadata API configuration.
        /// </summary>
        IStsMetadataApi StsMetadataApi { get; }

        /// <summary>
        /// STS Revocation API configuration.
        /// </summary>
        IStsRevocationApi StsRevocationApi { get; }

        /// <summary>
        /// STS Revocation Events Service Bus configuration.
        /// </summary>
        IStsRevocationEventsServiceBus StsRevocationEventsServiceBus { get; }

        /// <summary>
        /// Service-level configuration (cache intervals, etc.)
        /// </summary>
        IService Service { get; }

        // TODO: Add your external API configurations here. See .reference/ for patterns.
        // Example:
        // IPaymentApi PaymentApi { get; }
        // IInventoryApi InventoryApi { get; }

        /// <summary>
        /// EXAMPLE: Admin API key authentication configuration.
        /// Used by [AdminActionFilter] to validate X-Api-Key header for backend-to-backend endpoints.
        /// TODO: Include if your service has API key-protected endpoints; remove if all endpoints use STS.
        /// </summary>
        IAdmin Admin { get; }

        /// <summary>
        /// Event raised when a configuration key changes.
        /// </summary>
        event EventHandler<KeyChangedEventArgs> KeyChangedEvent;
    }

    /// <summary>
    /// Monitoring configuration interface.
    /// </summary>
    public interface IMonitoring
    {
        /// <summary>
        /// Application name used in logs and metrics.
        /// </summary>
        string ApplicationName { get; }

        /// <summary>
        /// Team name for ownership identification.
        /// </summary>
        string TeamName { get; }

        /// <summary>
        /// Minimum log level to emit.
        /// </summary>
        Level LoggerLevel { get; }

        /// <summary>
        /// Verbosity level for request/response logging.
        /// </summary>
        VerbosityLevel VerbosityLevel { get; }

        /// <summary>
        /// StatsD server address for metrics.
        /// </summary>
        string MetricsServer { get; }

        /// <summary>
        /// StatsD server port for metrics.
        /// </summary>
        int MetricsPort { get; }

        /// <summary>
        /// Properties to mask in logs for security.
        /// </summary>
        ISet<SensitiveData> SensitiveProperties { get; }

        /// <summary>
        /// Whether to log request/response content in global exception handler.
        /// </summary>
        bool GlobalExceptionHandlerContentLoggingEnabled { get; }

        /// <summary>
        /// Whether to serialize enums as strings in JSON log output.
        /// </summary>
        bool EnableStringEnumConverter { get; }

        /// <summary>
        /// Enum type names to exclude from string enum serialization.
        /// </summary>
        ISet<string> EnumNamesToExcludeFromStringEnumConverter { get; }

        /// <summary>
        /// Deployment region (e.g., "West", "North").
        /// </summary>
        string Region { get; }

        /// <summary>
        /// Whether running in development mode.
        /// </summary>
        bool IsDevelopment { get; }
    }

    /// <summary>
    /// Application Insights configuration interface.
    /// </summary>
    public interface IApplicationInsights
    {
        /// <summary>
        /// Application Insights instrumentation key.
        /// </summary>
        string InstrumentationKey { get; }
    }

    /// <summary>
    /// Feature flags and toggles interface.
    /// </summary>
    public interface IFeature
    {
        /// <summary>
        /// Whether to use circuit breaker policy for REST providers.
        /// </summary>
        bool UseCircuitBreakerPolicy { get; }

        // TODO: Add additional feature flags as needed
    }

    /// <summary>
    /// STS Validation API configuration interface.
    /// </summary>
    public interface IStsValidationApi
    {
        string BaseUrl { get; }
        int TimeoutInMs { get; }
    }

    /// <summary>
    /// STS Metadata API configuration interface.
    /// </summary>
    public interface IStsMetadataApi
    {
        string BaseUrl { get; }
        int TimeoutInMs { get; }
    }

    /// <summary>
    /// STS Revocation API configuration interface.
    /// </summary>
    public interface IStsRevocationApi
    {
        string BaseUrl { get; }
    }

    /// <summary>
    /// STS Revocation Events Service Bus configuration interface.
    /// </summary>
    public interface IStsRevocationEventsServiceBus
    {
        string ConnectionString { get; }
    }

    /// <summary>
    /// Service-level configuration interface.
    /// TODO: Add properties specific to your service.
    /// </summary>
    public interface IService
    {
        // TODO: Add service-specific configuration
        // Example:
        // int CryptoMetadataCacheRefreshIntervalMinutes { get; }
        // int DefaultPageSize { get; }
    }

    // TODO: Add external API/infrastructure config interfaces here. See .reference/ for patterns.

    /// <summary>
    /// EXAMPLE: Admin API key configuration interface.
    /// Provides access to configured secret keys for backend-to-backend authentication.
    /// TODO: Include if your service has API key-protected endpoints; remove if all endpoints use STS.
    /// </summary>
    public interface IAdmin
    {
        /// <summary>
        /// Collection of valid admin secret keys.
        /// Each key identifies a calling service.
        /// </summary>
        ICollection<AdminSecretKey> SecretKeys { get; }
    }

    /// <summary>
    /// Represents an admin secret key with its associated service name.
    /// </summary>
    public class AdminSecretKey
    {
        /// <summary>
        /// The secret key value sent in the X-Api-Key header.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// The name of the calling service (for monitoring/audit).
        /// </summary>
        public string Service { get; set; }
    }
}
