using System;
using Microsoft.AspNetCore.Mvc;
using dor-ctyech-mvp7.Api.Constants;
using dor-ctyech-mvp7.Api.Enumerations;
using dor-ctyech-mvp7.Api.Exceptions;
using dor-ctyech-mvp7.Domain.Enumerations;

namespace dor-ctyech-mvp7.Api.Dto.Requests
{
    /// <summary>
    /// Request DTO for getting resource details.
    /// Internalize() is in Extensions/GetResourceDetailExtensions.cs (not here).
    /// TODO: Rename this class and update properties for your specific endpoint.
    /// </summary>
    public sealed class GetResourceDetailRequest
    {
        /// <summary>
        /// The resource ID from the route.
        /// TODO: Rename to match your resource (e.g., OrderId, UserId).
        /// </summary>
        /// <example>resource-001</example>
        [FromRoute(Name = "resourceId")]
        public string ResourceId { get; set; }

        /// <summary>
        /// Optional: Include additional details.
        /// TODO: Add/remove query parameters as needed for your endpoint.
        /// </summary>
        /// <example>true</example>
        [FromQuery(Name = "includeDetails")]
        public bool IncludeDetails { get; set; }

        /// <summary>
        /// EXAMPLE: Optional filter by resource status (maps to ResourceStatus enum).
        /// Accepts the enum value name as a string (e.g., "Active", "Pending").
        /// </summary>
        /// <example>Active</example>
        [FromQuery(Name = "status")]
        public string Status { get; set; }

        /// <summary>
        /// Validates the request parameters.
        /// </summary>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(ResourceId))
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldIsRequiredFormat, nameof(ResourceId)),
                    ErrorCode.ResourceIdRequired);

            if (!string.IsNullOrWhiteSpace(Status) &&
                (!Enum.TryParse<ResourceStatus>(Status, true, out var status) ||
                 !Enum.IsDefined(typeof(ResourceStatus), status)))
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldMustBeValidFormat, nameof(Status)),
                    ErrorCode.InvalidResourceStatus);
        }
    }
}
