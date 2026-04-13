using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using dor-ctyech-mvp7.Api.Constants;
using dor-ctyech-mvp7.Api.Enumerations;
using dor-ctyech-mvp7.Api.Exceptions;

namespace dor-ctyech-mvp7.Api.Dto.Requests
{
    #region POST Request with Body Pattern

    /// <summary>
    /// EXAMPLE: POST request with [FromBody] on the Body PROPERTY (NOT on the method parameter).
    /// This is the correct pattern for all POST/PUT/PATCH endpoints.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class CreateResourceRequest
    {
        /// <summary>
        /// The request body. [FromBody] goes HERE on the DTO property, never on the controller method parameter.
        /// </summary>
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
        public CreateResourceRequestBody Body { get; set; }

        /// <summary>
        /// Parent validates Body != null, then delegates to Body.Validate() for field-level validation.
        /// </summary>
        public void Validate()
        {
            if (Body == null)
                throw new RequestValidationException(
                    ErrorMessageConsts.RequestBodyIsRequired,
                    ErrorCode.RequestBodyRequired);

            Body.Validate();
        }
    }

    /// <summary>
    /// The body payload for creating a resource.
    /// </summary>
    public sealed class CreateResourceRequestBody
    {
        /// <summary>
        /// The name of the resource to create.
        /// </summary>
        /// <example>My Resource</example>
        public string Name { get; set; }

        /// <summary>
        /// Optional description.
        /// </summary>
        /// <example>A description of the resource.</example>
        public string Description { get; set; }

        /// <summary>
        /// Validates body fields. Called by parent request's Validate() method.
        /// </summary>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldIsRequiredFormat, nameof(Name)),
                    ErrorCode.NameRequired);

            if (Name.Length > FieldsMaxLength.Name)
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldMaxLengthFormat, nameof(Name)),
                    ErrorCode.NameExceededMaximumLength);
        }
    }

    #endregion

    #region Pagination Requests

    public sealed class GetExampleItemsCursorRequest
    {
        /// <summary>
        /// Number of items per page (default: 50, max: 100).
        /// </summary>
        [FromQuery(Name = "pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// Token for next page (omit for first page).
        /// </summary>
        [FromQuery(Name = "pageToken")]
        public string PageToken { get; set; }

        public void Validate() { /* Example: add validation as needed */ }
    }

    public sealed class GetExampleItemsOffsetRequest
    {
        /// <summary>
        /// Page number (1-based, default: 1).
        /// </summary>
        [FromQuery(Name = "page")]
        public int? Page { get; set; }

        /// <summary>
        /// Number of items per page (default: 50, max: 100).
        /// </summary>
        [FromQuery(Name = "pageSize")]
        public int? PageSize { get; set; }

        public void Validate() { /* Example: add validation as needed */ }
    }

    #endregion
}
