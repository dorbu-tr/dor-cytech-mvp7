using dor-ctyech-mvp7.Application.Dto.Data;

namespace dor-ctyech-mvp7.Api.Dto.Data
{
    /// <summary>
    /// Resource item data object used within API responses.
    /// Nested complex objects go in Dto/Data/ — NOT in Dto/Responses/.
    /// TODO: Update properties for your specific resource.
    /// </summary>
    public sealed class ResourceItem
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        /// <example>resource-001</example>
        public string ResourceId { get; init; }

        /// <summary>
        /// The resource name.
        /// </summary>
        /// <example>My Resource</example>
        public string Name { get; init; }

        /// <summary>
        /// The resource description.
        /// </summary>
        /// <example>A brief description of the resource.</example>
        public string Description { get; init; }

        /// <summary>
        /// Creates a data item from an application-layer data object.
        /// </summary>
        public static ResourceItem FromData(ResourceData data)
        {
            return new ResourceItem
            {
                ResourceId = data.ResourceId,
                Name = data.Name,
                Description = data.Description
            };
        }
    }
}
