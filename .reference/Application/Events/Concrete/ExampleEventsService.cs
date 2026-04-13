using System.Text;
using System.Threading.Tasks;
using eToro.Infrastructure.Messaging.ServiceBus.Clients.Interfaces;
using eToro.Infrastructure.Messaging.ServiceBus.Entities.Concrete;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Monitoring.Concrete;
using eToro.Infrastructure.Monitoring.Enumerations;
using dor-ctyech-mvp7.Application.Events.Interfaces;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;
using Newtonsoft.Json;

namespace dor-ctyech-mvp7.Application.Events.Concrete
{
    /// <summary>
    /// EXAMPLE: Event publishing service using IServiceBusManager.
    /// Demonstrates publishing serialized events to Service Bus topics.
    /// TODO: Replace with your actual events service implementation.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public class ExampleEventsService : IExampleEventsService
    {
        private readonly IServiceBusManager _serviceBusManager;
        private readonly IConfigurationProvider _configurationProvider;
        private readonly MonitorWrapper _monitorWrapper;

        public ExampleEventsService(
            IServiceBusManager serviceBusManager,
            IConfigurationProvider configurationProvider,
            IMonitor monitor)
        {
            _serviceBusManager = serviceBusManager;
            _configurationProvider = configurationProvider;
            _monitorWrapper = new MonitorWrapper(monitor, ComponentType.MessageHandler, GetType().Name);
        }

        /// <inheritdoc />
        public async Task<bool> SendEventAsync<T>(string topicName, T eventData)
        {
            return await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                var message = new Message(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(eventData)));

                var clientTopicName = $"{_configurationProvider.ExampleServiceBus.ClientNamePrefix}:{topicName}";
                monitorData.Logs.clientTopicName = clientTopicName;

                await _serviceBusManager.GetTopicClient(clientTopicName).PublishAsync(message);

                return true;
            }, new { TopicName = topicName, Event = eventData });
        }
    }
}
