using System.Threading.Tasks;
using eToro.Infrastructure.Messaging.Serialization.Entities.Interfaces;

namespace dor-ctyech-mvp7.Application.Events.Interfaces
{
    /// <summary>
    /// EXAMPLE: Event Hub publishing service interface.
    /// TODO: Replace with your actual Event Hub events service interface.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public interface IExampleEventHubService
    {
        /// <summary>
        /// Publishes an event to the configured Event Hub.
        /// Event data must implement IMessage for serialization.
        /// </summary>
        Task PublishEventAsync<T>(T eventData) where T : class, IMessage;
    }
}
