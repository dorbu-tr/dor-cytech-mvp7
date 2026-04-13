using Microsoft.AspNetCore.Mvc;
using dor-ctyech-mvp7.Api.Constants;
using dor-ctyech-mvp7.Api.Enumerations;
using dor-ctyech-mvp7.Api.Exceptions;

namespace dor-ctyech-mvp7.Api.Dto.Requests
{
    /// <summary>
    /// EXAMPLE: DELETE request with path parameter only.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class DeleteResourceRequest
    {
        /// <summary>
        /// The resource identifier from the URL path.
        /// </summary>
        [FromRoute(Name = "resourceId")]
        public string ResourceId { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(ResourceId))
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldIsRequiredFormat, nameof(ResourceId)),
                    ErrorCode.ResourceIdRequired);
        }
    }
}
