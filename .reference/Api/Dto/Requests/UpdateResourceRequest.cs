using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using dor-ctyech-mvp7.Api.Constants;
using dor-ctyech-mvp7.Api.Enumerations;
using dor-ctyech-mvp7.Api.Exceptions;

namespace dor-ctyech-mvp7.Api.Dto.Requests
{
    /// <summary>
    /// EXAMPLE: PUT request with path parameter and body.
    /// Demonstrates [FromRoute] + [FromBody] on a single request DTO.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class UpdateResourceRequest
    {
        /// <summary>
        /// The resource identifier from the URL path.
        /// </summary>
        [FromRoute(Name = "resourceId")]
        public string ResourceId { get; set; }

        /// <summary>
        /// The request body containing fields to update.
        /// </summary>
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
        public UpdateResourceRequestBody Body { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(ResourceId))
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldIsRequiredFormat, nameof(ResourceId)),
                    ErrorCode.ResourceIdRequired);

            if (Body == null)
                throw new RequestValidationException(
                    ErrorMessageConsts.RequestBodyIsRequired,
                    ErrorCode.RequestBodyRequired);

            Body.Validate();
        }
    }

    /// <summary>
    /// Body payload for updating a resource.
    /// At least one field must be provided.
    /// </summary>
    public sealed class UpdateResourceRequestBody
    {
        /// <example>Updated Resource Name</example>
        public string Name { get; set; }

        /// <example>Updated description.</example>
        public string Description { get; set; }

        /// <example>https://cdn.example.com/icon.png</example>
        public string Url { get; set; }

        public void Validate()
        {
            if (Name == null && Description == null && Url == null)
                throw new RequestValidationException(
                    ErrorMessageConsts.AtLeastOneFieldRequired,
                    ErrorCode.AtLeastOneFieldRequired);

            if (Name != null && string.IsNullOrWhiteSpace(Name))
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldMustNotBeEmptyFormat, nameof(Name)),
                    ErrorCode.NameRequired);

            if (Name != null && Name.Length > FieldsMaxLength.Name)
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldMaxLengthFormat, nameof(Name)),
                    ErrorCode.NameExceededMaximumLength);

            if (Url != null && Url.Length > FieldsMaxLength.Url)
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.FieldMaxLengthFormat, nameof(Url)),
                    ErrorCode.UrlExceededMaxLength);

            if (Url != null && !Uri.IsWellFormedUriString(Url, UriKind.Absolute))
                throw new RequestValidationException(
                    string.Format(ErrorMessageConsts.InvalidUriFormat, nameof(Url)),
                    ErrorCode.UrlInvalidUri);
        }
    }
}
