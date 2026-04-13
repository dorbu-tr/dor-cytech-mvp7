using System.Collections.Generic;
using dor-ctyech-mvp7.Api.Dto.Data;

namespace dor-ctyech-mvp7.Api.Dto.Responses
{
    /// <summary>
    /// Response DTO for getting all resources.
    /// Only the top-level response lives here. Nested complex objects go in Dto/Data/.
    /// TODO: Rename and update for your specific endpoint.
    /// </summary>
    public sealed class GetResourcesResponse
    {
        /// <summary>
        /// List of resources.
        /// </summary>
        public IReadOnlyList<ResourceItem> Resources { get; init; }
    }
}
