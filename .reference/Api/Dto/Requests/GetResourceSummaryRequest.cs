using Microsoft.AspNetCore.Mvc;
using dor-ctyech-mvp7.Api.Constants;
using dor-ctyech-mvp7.Api.Enumerations;
using dor-ctyech-mvp7.Api.Exceptions;

namespace dor-ctyech-mvp7.Api.Dto.Requests
{
    /// <summary>
    /// EXAMPLE: Request DTO for an API key-protected endpoint (backend-to-backend).
    /// Unlike STS-protected requests, there is no GCID from authentication.
    /// Internalize() is in Extensions/GetResourceSummaryExtensions.cs (not here).
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class GetResourceSummaryRequest
    {
        /// <summary>
        /// The resource ID from the route.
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
