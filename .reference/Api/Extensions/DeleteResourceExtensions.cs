using dor-ctyech-mvp7.Api.Dto.Requests;
using dor-ctyech-mvp7.Application.Dto.Parameters;

namespace dor-ctyech-mvp7.Api.Extensions
{
    /// <summary>
    /// EXAMPLE: Internalize extension method for the DELETE resource pattern.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public static class DeleteResourceExtensions
    {
        public static DeleteResourceParameters Internalize(this DeleteResourceRequest request, int gcid)
            => new()
            {
                Gcid = gcid,
                ResourceId = request.ResourceId
            };
    }
}
