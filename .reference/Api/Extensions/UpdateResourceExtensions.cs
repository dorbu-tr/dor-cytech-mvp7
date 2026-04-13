using dor-ctyech-mvp7.Api.Dto.Requests;
using dor-ctyech-mvp7.Api.Dto.Data;
using dor-ctyech-mvp7.Api.Dto.Responses;
using dor-ctyech-mvp7.Application.Dto.Parameters;
using dor-ctyech-mvp7.Application.Dto.Results;

namespace dor-ctyech-mvp7.Api.Extensions
{
    /// <summary>
    /// EXAMPLE: Internalize/Externalize extension methods for the PUT update resource pattern.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public static class UpdateResourceExtensions
    {
        public static UpdateResourceParameters Internalize(this UpdateResourceRequest request, int gcid)
            => new()
            {
                Gcid = gcid,
                ResourceId = request.ResourceId,
                Name = request.Body.Name,
                Description = request.Body.Description
            };

        public static UpdateResourceResponse Externalize(this UpdateResourceResult result)
            => new()
            {
                Resource = ResourceItem.FromData(result.Resource)
            };
    }
}
