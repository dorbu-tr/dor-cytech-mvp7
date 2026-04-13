using eToro.Infrastructure.CentralConfigurationManager.Interfaces;
using eToro.Infrastructure.Logging.Builders;
using eToro.Infrastructure.Logging.Entities;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Enumerations;
using eToro.Infrastructure.Static.Caching;
using eToro.Infrastructure.Tests.Component.DependencyInjection.Extensions;
using eToro.Infrastructure.Tests.Component.Extensions;
using dor-ctyech-mvp7.Api.Bootstrap;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace dor-ctyech-mvp7.Tests.Component.Bootstrap
{
    /// <summary>
    /// Component test bootstrapper that extends the API bootstrapper with mock configurations.
    /// Only mandatory dependencies are mocked here. When you add an optional dependency to
    /// Bootstrapper.cs, also add a matching override here to mock it in tests.
    /// See .cursor/skills/team/component-testing/SKILL.md for per-dependency mock patterns.
    /// </summary>
    public class ComponentTestBootstrapper : Bootstrapper
    {
        public override async Task<IMvcBuilder> ConfigureServicesAsync(IServiceCollection services)
        {
            var mvcBuilder = await base.ConfigureServicesAsync(services);

            mvcBuilder.AddControllers();

            return mvcBuilder;
        }

        protected override void RegisterMockableProviders(IServiceCollection services)
        {
            // TODO: Add your provider mocks here
            // Example: services.AddSingletonMock<IPaymentApiProvider>();
            services.AddSingletonMock<IStaticCacheRepository>();
        }

        protected override Task<ICcm> AddCcmAsync(IServiceCollection services)
        {
            var ccm = services.AddSingletonMock<ICcm>();
            return Task.FromResult(ccm.Object);
        }

        protected override IConfigurationProvider AddConfigurationProvider(IServiceCollection services, ICcm ccm)
        {
            var monitoringMock = new Mock<IMonitoring>();
            var applicationInsightsMock = new Mock<IApplicationInsights>();
            var featureMock = new Mock<IFeature>();
            var stsValidationApiMock = new Mock<IStsValidationApi>();
            var stsMetadataApiMock = new Mock<IStsMetadataApi>();
            var stsRevocationApiMock = new Mock<IStsRevocationApi>();
            var stsRevocationEventsServiceBusMock = new Mock<IStsRevocationEventsServiceBus>();
            var serviceMock = new Mock<IService>();
            var adminMock = new Mock<IAdmin>();
            var configurationProviderMock = new Mock<IConfigurationProvider>();

            SetupMonitoring(monitoringMock);
            SetupApplicationInsights(applicationInsightsMock);
            SetupFeature(featureMock);
            SetupStsValidationApi(stsValidationApiMock);
            SetupStsMetadataApi(stsMetadataApiMock);
            SetupStsRevocationApi(stsRevocationApiMock);
            SetupStsRevocationEventsServiceBus(stsRevocationEventsServiceBusMock);
            SetupAdmin(adminMock);

            configurationProviderMock.Setup(x => x.Monitoring).Returns(monitoringMock.Object);
            configurationProviderMock.Setup(x => x.ApplicationInsights).Returns(applicationInsightsMock.Object);
            configurationProviderMock.Setup(x => x.Feature).Returns(featureMock.Object);
            configurationProviderMock.Setup(x => x.StsValidationApi).Returns(stsValidationApiMock.Object);
            configurationProviderMock.Setup(x => x.StsMetadataApi).Returns(stsMetadataApiMock.Object);
            configurationProviderMock.Setup(x => x.StsRevocationApi).Returns(stsRevocationApiMock.Object);
            configurationProviderMock.Setup(x => x.StsRevocationEventsServiceBus).Returns(stsRevocationEventsServiceBusMock.Object);
            configurationProviderMock.Setup(x => x.Service).Returns(serviceMock.Object);
            configurationProviderMock.Setup(x => x.Admin).Returns(adminMock.Object);

            services.AddSingleton(configurationProviderMock.Object);

            return configurationProviderMock.Object;
        }

        protected override void AddLoggerAppender(LoggerBuilder options)
        {
            options.AddTraceAppender();
        }

        protected override void AddSwagger(IServiceCollection services) { }

        protected override void UseSwagger(IApplicationBuilder app) { }

        protected override void UseCcm(IApplicationBuilder app) { }

        protected override Task PostInitializeAsync(IApplicationBuilder app) => Task.CompletedTask;

        #region Setup Helpers

        private static void SetupMonitoring(Mock<IMonitoring> monitoringMock)
        {
            monitoringMock.Setup(x => x.IsDevelopment).Returns(true);
            monitoringMock.Setup(x => x.Region).Returns("Region");
            monitoringMock.Setup(x => x.LoggerLevel).Returns(Level.Info);
            monitoringMock.Setup(x => x.MetricsServer).Returns("127.0.0.1");
            monitoringMock.Setup(x => x.MetricsPort).Returns(8125);
            monitoringMock.Setup(x => x.ApplicationName).Returns("dor-ctyech-mvp7.Api.Component.Tests");
            monitoringMock.Setup(x => x.TeamName).Returns("{YourTeamName}");
            monitoringMock.Setup(x => x.VerbosityLevel).Returns(VerbosityLevel.Normal);
            monitoringMock.Setup(x => x.GlobalExceptionHandlerContentLoggingEnabled).Returns(false);
            monitoringMock.Setup(x => x.SensitiveProperties).Returns(new HashSet<SensitiveData>());
        }

        private static void SetupApplicationInsights(Mock<IApplicationInsights> applicationInsightsMock)
        {
            applicationInsightsMock.Setup(x => x.InstrumentationKey).Returns(string.Empty);
        }

        private static void SetupFeature(Mock<IFeature> featureMock)
        {
            featureMock.Setup(x => x.UseCircuitBreakerPolicy).Returns(false);
        }

        private static void SetupStsValidationApi(Mock<IStsValidationApi> mock)
        {
            mock.Setup(x => x.BaseUrl).Returns("http://localhost");
            mock.Setup(x => x.TimeoutInMs).Returns(5000);
        }

        private static void SetupStsMetadataApi(Mock<IStsMetadataApi> mock)
        {
            mock.Setup(x => x.BaseUrl).Returns("http://localhost");
            mock.Setup(x => x.TimeoutInMs).Returns(5000);
        }

        private static void SetupStsRevocationApi(Mock<IStsRevocationApi> mock)
        {
            mock.Setup(x => x.BaseUrl).Returns("http://localhost");
        }

        private static void SetupStsRevocationEventsServiceBus(Mock<IStsRevocationEventsServiceBus> mock)
        {
            mock.Setup(x => x.ConnectionString).Returns("Endpoint=sb://localhost/;SharedAccessKeyName=test;SharedAccessKey=test");
        }

        private static void SetupAdmin(Mock<IAdmin> mock)
        {
            mock.Setup(x => x.SecretKeys).Returns(new List<AdminSecretKey>
            {
                new() { Key = "TestApiKey", Service = "TestService" }
            });
        }

        #endregion
    }
}
