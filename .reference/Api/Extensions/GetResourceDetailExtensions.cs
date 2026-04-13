using dor-ctyech-mvp7.Api.Dto.Requests;
using dor-ctyech-mvp7.Api.Dto.Responses;
using dor-ctyech-mvp7.Application.Dto.Parameters;
using dor-ctyech-mvp7.Application.Dto.Results;

namespace dor-ctyech-mvp7.Api.Extensions
{
    /// <summary>
    /// EXAMPLE: Internalize/Externalize extensions for GET single resource endpoint.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public static class GetResourceDetailExtensions
    {
        /// <summary>
        /// Converts the API request to application parameters.
        /// </summary>
        public static GetResourceDetailParameters Internalize(this GetResourceDetailRequest request, string authorizationToken)
        {
            return new GetResourceDetailParameters
            {
                ResourceId = request.ResourceId,
                IncludeDetails = request.IncludeDetails,
                AuthorizationToken = authorizationToken
            };
        }

        /// <summary>
        /// Converts the application result to an API response.
        /// </summary>
        public static GetResourceDetailResponse Externalize(this GetResourceDetailResult result)
        {
            return new GetResourceDetailResponse
            {
                ResourceId = result.ResourceId,
                Name = result.Name,
                Description = result.Description,
                AdditionalDetails = result.AdditionalDetails
            };
        }
    }
}
