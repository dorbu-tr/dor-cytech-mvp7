using System.Threading.Tasks;

namespace dor-ctyech-mvp7.Application.Events.Interfaces
{
    /// <summary>
    /// EXAMPLE: Event publishing service interface for Service Bus.
    /// TODO: Replace with your actual events service interface.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public interface IExampleEventsService
    {
        /// <summary>
        /// Publishes an event to the specified Service Bus topic.
        /// </summary>
        Task<bool> SendEventAsync<T>(string topicName, T eventData);
    }
}
