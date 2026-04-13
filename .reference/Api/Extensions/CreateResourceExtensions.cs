using dor-ctyech-mvp7.Api.Dto.Requests;
using dor-ctyech-mvp7.Api.Dto.Responses;
using dor-ctyech-mvp7.Application.Dto.Parameters;
using dor-ctyech-mvp7.Application.Dto.Results;

namespace dor-ctyech-mvp7.Api.Extensions
{
    /// <summary>
    /// EXAMPLE: Internalize/Externalize extension methods for the POST create resource pattern.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public static class CreateResourceExtensions
    {
        /// <summary>
        /// Converts the API request to application parameters.
        /// </summary>
        public static CreateResourceParameters Internalize(this CreateResourceRequest request, int gcid)
            => new()
            {
                Gcid = gcid,
                Name = request.Body.Name,
                Description = request.Body.Description
            };

        /// <summary>
        /// Converts the application result to an API response.
        /// </summary>
        public static CreateResourceResponse Externalize(this CreateResourceResult result)
            => new()
            {
                ResourceId = result.ResourceId,
                Name = result.Name
            };
    }
}
