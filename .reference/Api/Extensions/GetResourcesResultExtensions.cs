using System.Collections.Generic;
using System.Linq;
using dor-ctyech-mvp7.Api.Dto.Data;
using dor-ctyech-mvp7.Api.Dto.Responses;
using dor-ctyech-mvp7.Application.Dto.Data;
using dor-ctyech-mvp7.Application.Dto.Results;

namespace dor-ctyech-mvp7.Api.Extensions
{
    /// <summary>
    /// Extensions for converting GetResourcesResult to API response.
    /// </summary>
    public static class GetResourcesResultExtensions
    {
        /// <summary>
        /// Converts the result to an API response.
        /// </summary>
        public static GetResourcesResponse Externalize(this GetResourcesResult result)
        {
            return new GetResourcesResponse
            {
                Resources = result.Resources?.ExternalizeAll() ?? []
            };
        }

        /// <summary>
        /// Converts a list of application-layer data objects to API data items.
        /// Use this pattern for collection conversions instead of inline Select().
        /// </summary>
        public static IReadOnlyList<ResourceItem> ExternalizeAll(this IEnumerable<ResourceData> items)
        {
            return items.Select(ResourceItem.FromData).ToList();
        }
    }
}
