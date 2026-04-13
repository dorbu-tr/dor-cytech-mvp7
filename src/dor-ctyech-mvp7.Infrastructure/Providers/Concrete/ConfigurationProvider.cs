using System;
using System.Collections.Generic;
using System.Linq;
using eToro.Infrastructure.CentralConfigurationManager.Events;
using eToro.Infrastructure.CentralConfigurationManager.Interfaces;
using eToro.Infrastructure.Logging.Entities;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Enumerations;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Concrete
{
    /// <summary>
    /// Configuration provider implementation.
    /// All configuration comes from CCM (Central Configuration Manager).
    /// </summary>
    public sealed class ConfigurationProvider : IConfigurationProvider
    {
        private readonly ICcm _ccm;

        public ConfigurationProvider(ICcm ccm)
        {
            _ccm = ccm;
            
            Monitoring = new Monitoring(ccm);
            ApplicationInsights = new ApplicationInsights(ccm);
            Feature = new Feature(ccm);
            StsValidationApi = new StsValidationApi(ccm);
            StsMetadataApi = new StsMetadataApi(ccm);
            StsRevocationApi = new StsRevocationApi(ccm);
            StsRevocationEventsServiceBus = new StsRevocationEventsServiceBus(ccm);
            Service = new Service(ccm);
            Admin = new Admin(ccm);
            // TODO: Initialize additional API configs here

            _ccm.KeyChanged += KeyChanged;
        }

        public IMonitoring Monitoring { get; }
        public IApplicationInsights ApplicationInsights { get; }
        public IFeature Feature { get; }
        public IStsValidationApi StsValidationApi { get; }
        public IStsMetadataApi StsMetadataApi { get; }
        public IStsRevocationApi StsRevocationApi { get; }
        public IStsRevocationEventsServiceBus StsRevocationEventsServiceBus { get; }
        public IService Service { get; }
        public IAdmin Admin { get; }
        // TODO: Expose additional API configs here

        public event EventHandler<KeyChangedEventArgs> KeyChangedEvent;

        private void KeyChanged(object sender, KeyChangedEventArgs e)
        {
            KeyChangedEvent?.Invoke(sender, e);
        }
    }

    public sealed class Monitoring : IMonitoring
    {
        private readonly ICcm _ccm;

        public Monitoring(ICcm ccm) => _ccm = ccm;

        // TODO: Update ApplicationName and TeamName for your service
        public string ApplicationName => "dor-ctyech-mvp7.Api";
        // TODO: Update the team name for your service. This is used for monitoring dashboards and alerts, so it's important to set it to the correct value.
        public string TeamName => "InfraTeam";
        public Level LoggerLevel => _ccm.GetValueOrDefault("Monitoring_LoggerLevel", Level.Info);
        public VerbosityLevel VerbosityLevel => _ccm.GetValueOrDefault("Monitoring_VerbosityLevel", VerbosityLevel.Normal);
        public string MetricsServer => _ccm.GetValue("StatsDIP");
        public int MetricsPort => _ccm.GetValue<int>("Monitoring_Metrics_Port");
        public ISet<SensitiveData> SensitiveProperties => _ccm
            .GetJsonValue<ISet<string>>("Monitoring_SensitiveProperties")
            .Select(property => new SensitiveData(property, SensitiveDataAction.Mask))
            .ToHashSet();
        public bool GlobalExceptionHandlerContentLoggingEnabled => 
            _ccm.GetValueOrDefault("Monitoring_GlobalExceptionHandlerContentLoggingEnabled", false);
        public string Region => _ccm.GetValue("Monitoring_Region");
        public bool IsDevelopment => _ccm.GetValueOrDefault("Monitoring_IsDevelopment", false);
        public bool EnableStringEnumConverter => _ccm.GetValueOrDefault("Monitoring_EnableStringEnumConverter", false);
        public ISet<string> EnumNamesToExcludeFromStringEnumConverter => _ccm
            .GetJsonValueOrDefault<ISet<string>>("Monitoring_EnumNamesToExcludeFromStringEnumConverter", new HashSet<string>());
    }

    public sealed class ApplicationInsights : IApplicationInsights
    {
        private readonly ICcm _ccm;

        public ApplicationInsights(ICcm ccm) => _ccm = ccm;

        public string InstrumentationKey => _ccm.GetValue("ApplicationInsights_InstrumentationKey");
    }

    public sealed class Feature : IFeature
    {
        private readonly ICcm _ccm;

        public Feature(ICcm ccm) => _ccm = ccm;

        public bool UseCircuitBreakerPolicy => _ccm.GetValueOrDefault("FeatureUseCircuitBreakerPolicy", true);
        // TODO: Add additional feature flags
    }

    public sealed class StsValidationApi : IStsValidationApi
    {
        private readonly ICcm _ccm;

        public StsValidationApi(ICcm ccm) => _ccm = ccm;

        public string BaseUrl => _ccm.GetValue("StsValidationApiUrl");
        public int TimeoutInMs => _ccm.GetValueOrDefault("StsValidationApiTimeoutInMs", 5000);
    }

    public sealed class StsMetadataApi : IStsMetadataApi
    {
        private readonly ICcm _ccm;

        public StsMetadataApi(ICcm ccm) => _ccm = ccm;

        public string BaseUrl => _ccm.GetValue("StsMetadataApiUrl");
        public int TimeoutInMs => _ccm.GetValueOrDefault("StsMetadataApiTimeoutInMs", 5000);
    }

    public sealed class StsRevocationApi : IStsRevocationApi
    {
        private readonly ICcm _ccm;

        public StsRevocationApi(ICcm ccm) => _ccm = ccm;

        public string BaseUrl => _ccm.GetValue("StsRevocationApiUrl");
    }

    public sealed class StsRevocationEventsServiceBus : IStsRevocationEventsServiceBus
    {
        private readonly ICcm _ccm;

        public StsRevocationEventsServiceBus(ICcm ccm) => _ccm = ccm;

        public string ConnectionString => _ccm.GetValue("StsRevocationEventsServiceBusConnectionString");
    }

    public sealed class Service : IService
    {
        private readonly ICcm _ccm;

        public Service(ICcm ccm) => _ccm = ccm;

        // TODO: Add service-specific configuration
        // Example:
        // public int CryptoMetadataCacheRefreshIntervalMinutes => _ccm.GetValueOrDefault("Service_CryptoMetadataCacheRefreshIntervalMinutes", 5);
    }

    // TODO: Add external API/infrastructure config classes here. See .reference/ for patterns.

    /// <summary>
    /// EXAMPLE: Admin API key configuration.
    /// Reads secret keys from CCM (KeyVault) for backend-to-backend authentication.
    /// TODO: Include if your service has API key-protected endpoints; remove if all endpoints use STS.
    /// </summary>
    public sealed class Admin : IAdmin
    {
        private readonly ICcm _ccm;

        public Admin(ICcm ccm) => _ccm = ccm;

        public ICollection<AdminSecretKey> SecretKeys => _ccm.GetJsonValue<ISet<AdminSecretKey>>("AdminSecretKeys");
    }
}
