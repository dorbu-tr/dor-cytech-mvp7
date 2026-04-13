using System.Collections.Generic;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Dto.Responses
{
    /// <summary>
    /// Response DTO from external API for getting resources.
    /// TODO: Rename and update to match your actual external API response.
    /// </summary>
    public sealed class GetExampleResourcesResponse
    {
        /// <summary>
        /// List of resources from the external API.
        /// </summary>
        public List<ExampleResourceItem> Resources { get; set; }
    }

    /// <summary>
    /// Resource item from external API.
    /// TODO: Update properties to match your actual external API response.
    /// </summary>
    public sealed class ExampleResourceItem
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The resource name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The resource description.
        /// </summary>
        public string Description { get; set; }
    }
}
