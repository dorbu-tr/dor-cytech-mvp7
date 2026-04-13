using dor-ctyech-mvp7.Api.Dto.Requests;
using dor-ctyech-mvp7.Api.Dto.Responses;
using dor-ctyech-mvp7.Application.Dto.Parameters;
using dor-ctyech-mvp7.Application.Dto.Results;

namespace dor-ctyech-mvp7.Api.Extensions
{
    /// <summary>
    /// EXAMPLE: Internalize/Externalize extensions for API key-protected endpoint.
    /// Note: Internalize() has no GCID parameter — backend-to-backend endpoints don't have STS context.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public static class GetResourceSummaryExtensions
    {
        /// <summary>
        /// Converts the API request to application parameters.
        /// </summary>
        public static GetResourceSummaryParameters Internalize(this GetResourceSummaryRequest request)
        {
            return new GetResourceSummaryParameters
            {
                ResourceId = request.ResourceId
            };
        }

        /// <summary>
        /// Converts the application result to an API response.
        /// </summary>
        public static GetResourceSummaryResponse Externalize(this GetResourceSummaryResult result)
        {
            return new GetResourceSummaryResponse
            {
                ResourceId = result.ResourceId,
                Name = result.Name,
                Status = result.Status
            };
        }
    }
}
