using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using eToro.Infrastructure.Auth.Sts.Entities.Response;
using eToro.Infrastructure.Messaging.EventHubs.Interfaces;
using eToro.Infrastructure.Messaging.ServiceBus.Clients.Interfaces;
using eToro.Infrastructure.Monitoring.Builders;
using eToro.Infrastructure.Providers.DocumentDb.Cosmos.Interfaces;
using eToro.Infrastructure.Static.Caching;
using eToro.Infrastructure.Tests.Component;
using Moq;
using Newtonsoft.Json;
using NUnit.Framework;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;
using dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Concrete;
using dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Interfaces;
using dor-ctyech-mvp7.Tests.Component.Bootstrap;

namespace dor-ctyech-mvp7.Tests.Component.Tests.Abstract
{
    /// <summary>
    /// Base class for component tests.
    /// Provides access to mocks and test providers.
    /// </summary>
    [TestFixture]
    [Category("ComponentTests")]
    public abstract class TestsBase : ComponentTestBase<Startup>
    {
        #region Properties

        protected ITemplateApiProvider TemplateApiProvider { get; private set; }

        // TODO: Add your REST API provider mocks here
        // Example: protected Mock<IPaymentApiProvider> PaymentApiProviderMock { get; private set; }

        /// <summary>
        /// Mock for Static Cache Repository.
        /// </summary>
        protected Mock<IStaticCacheRepository> StaticCacheRepositoryMock { get; private set; }

        /// <summary>
        /// Mock for Service Bus topic client — verify PublishAsync calls.
        /// </summary>
        protected Mock<IServiceBusTopicClient> ServiceBusTopicClientMock { get; private set; }

        /// <summary>
        /// Mock for Service Bus manager — controls which topic client is returned.
        /// </summary>
        protected Mock<IServiceBusManager> ServiceBusManagerMock { get; private set; }

        /// <summary>
        /// Mock for Cosmos DB provider — setup Get, Create, Query responses.
        /// </summary>
        protected Mock<ICosmosProvider> CosmosProviderMock { get; private set; }

        /// <summary>
        /// Mock for Event Hub producer client — verify PublishAsync calls.
        /// </summary>
        protected Mock<IEventHubProducerClient> EventHubProducerClientMock { get; private set; }

        /// <summary>
        /// Mock for Event Hub manager — controls which producer is returned.
        /// </summary>
        protected Mock<IEventHubManager> EventHubManagerMock { get; private set; }

        /// <summary>
        /// Mock for Configuration Provider.
        /// </summary>
        protected Mock<IConfigurationProvider> ConfigurationProviderMock { get; private set; }

        #endregion

        #region Setup / Teardown

        [SetUp]
        public new void SetUp()
        {
            ResetAllMocks();
        }

        [OneTimeSetUp]
        public void Init()
        {
            TemplateApiProvider = new TemplateApiProvider(
                MonitorBuilder.CreateMock(),
                TestClient.Client);

            // TODO: Initialize your provider mocks here
            // Example: PaymentApiProviderMock = GetServiceMock<IPaymentApiProvider>();
            StaticCacheRepositoryMock = GetServiceMock<IStaticCacheRepository>();
            ServiceBusTopicClientMock = GetServiceMock<IServiceBusTopicClient>();
            ServiceBusManagerMock = GetServiceMock<IServiceBusManager>();
            CosmosProviderMock = GetServiceMock<ICosmosProvider>();
            EventHubProducerClientMock = GetServiceMock<IEventHubProducerClient>();
            EventHubManagerMock = GetServiceMock<IEventHubManager>();
            ConfigurationProviderMock = GetServiceMock<IConfigurationProvider>();
        }

        #endregion

        #region Auth Helpers

        private const int DefaultMockGcid = 12345678;

        /// <summary>
        /// Creates a ValidateResponse for STS mock authentication.
        /// </summary>
        protected static ValidateResponse CreateValidateResponse(int gcid = DefaultMockGcid)
        {
            return new ValidateResponse
            {
                Gcid = gcid,
                StatusCode = HttpStatusCode.OK
            };
        }

        /// <summary>
        /// Builds mock auth headers for STS-authenticated endpoints.
        /// Encodes a ValidateResponse as Base64 for both Authorization and X-STS-MOCKED-VALIDATE-RESPONSE headers.
        /// Usage: pass the returned dictionary as headers when calling the test API provider.
        /// </summary>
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

        #endregion

        #region Mock Reset Helpers

        protected void ResetAllMocks()
        {
            // TODO: Reset your provider mocks here
            // Example: PaymentApiProviderMock?.Reset();
            StaticCacheRepositoryMock?.Reset();
            ServiceBusTopicClientMock?.Reset();
            CosmosProviderMock?.Reset();
            EventHubProducerClientMock?.Reset();

            SetupServiceBusDefaults();
            SetupEventHubDefaults();
        }

        /// <summary>
        /// Re-establishes default Event Hub mock wiring after Reset().
        /// GetProducer returns the mocked producer client; PublishAsync completes.
        /// </summary>
        private void SetupEventHubDefaults()
        {
            if (EventHubManagerMock == null || EventHubProducerClientMock == null)
                return;

            EventHubManagerMock
                .Setup(x => x.GetProducer(It.IsAny<string>()))
                .Returns(EventHubProducerClientMock.Object);

            EventHubProducerClientMock
                .Setup(x => x.PublishAsync(
                    It.IsAny<eToro.Infrastructure.Messaging.EventHubs.Entities.MessageData>(),
                    It.IsAny<string>(),
                    It.IsAny<System.Threading.CancellationToken>()))
                .Returns(Task.CompletedTask);
        }

        /// <summary>
        /// Re-establishes default Service Bus mock wiring after Reset().
        /// GetTopicClient returns the mocked topic client; PublishAsync completes.
        /// </summary>
        private void SetupServiceBusDefaults()
        {
            if (ServiceBusManagerMock == null || ServiceBusTopicClientMock == null)
                return;

            ServiceBusManagerMock
                .Setup(x => x.GetTopicClient(It.IsAny<string>()))
                .Returns(ServiceBusTopicClientMock.Object);

            ServiceBusTopicClientMock
                .Setup(x => x.PublishAsync(
                    It.IsAny<eToro.Infrastructure.Messaging.ServiceBus.Entities.Concrete.Message>(),
                    It.IsAny<eToro.Infrastructure.Monitoring.Enumerations.VerbosityLevel>()))
                .Returns(Task.CompletedTask);
        }

        #endregion
    }
}
