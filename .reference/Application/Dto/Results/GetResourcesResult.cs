using System.Collections.Generic;
using dor-ctyech-mvp7.Application.Dto.Data;

namespace dor-ctyech-mvp7.Application.Dto.Results
{
    /// <summary>
    /// Result for getting all resources.
    /// TODO: Rename and update for your specific use case.
    /// </summary>
    public sealed class GetResourcesResult
    {
        /// <summary>
        /// List of resources.
        /// </summary>
        public IReadOnlyList<ResourceData> Resources { get; init; }
    }
}
