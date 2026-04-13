using System;
using System.Threading.Tasks;
using eToro.Infrastructure.Messaging.EventHubs.Entities;
using eToro.Infrastructure.Messaging.EventHubs.Interfaces;
using eToro.Infrastructure.Messaging.Serialization.Entities.Interfaces;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Monitoring.Concrete;
using eToro.Infrastructure.Monitoring.Enumerations;
using dor-ctyech-mvp7.Application.Events.Interfaces;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Application.Events.Concrete
{
    /// <summary>
    /// EXAMPLE: Event Hub publishing service using IEventHubManager.
    /// Demonstrates publishing events to an Event Hub producer.
    /// TODO: Replace with your actual Event Hub service implementation.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public class ExampleEventHubService : IExampleEventHubService
    {
        private readonly IEventHubManager _eventHubManager;
        private readonly IConfigurationProvider _configurationProvider;
        private readonly MonitorWrapper _monitorWrapper;

        public ExampleEventHubService(
            IEventHubManager eventHubManager,
            IConfigurationProvider configurationProvider,
            IMonitor monitor)
        {
            _eventHubManager = eventHubManager;
            _configurationProvider = configurationProvider;
            _monitorWrapper = new MonitorWrapper(monitor, ComponentType.MessageHandler, GetType().Name);
        }

        /// <inheritdoc />
        public async Task PublishEventAsync<T>(T eventData) where T : class, IMessage
        {
            await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                var messageData = new MessageData
                {
                    MessageId = Guid.NewGuid(),
                    Body = eventData
                };

                var producer = _eventHubManager.GetProducer(_configurationProvider.ExampleEventHub.ProducerName);

                monitorData.Logs.ProducerName = _configurationProvider.ExampleEventHub.ProducerName;
                monitorData.Logs.MessageId = messageData.MessageId;

                await producer.PublishAsync(messageData);
            }, new { Event = eventData }, catchExceptions: false);
        }
    }
}
