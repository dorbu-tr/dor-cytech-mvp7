namespace dor-ctyech-mvp7.Api.Dto.Responses
{
    /// <summary>
    /// Response DTO for getting resource details.
    /// TODO: Rename and update for your specific endpoint.
    /// </summary>
    public sealed class GetResourceDetailResponse
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        /// <example>resource-001</example>
        public string ResourceId { get; init; }

        /// <summary>
        /// The resource name.
        /// </summary>
        /// <example>My Resource</example>
        public string Name { get; init; }

        /// <summary>
        /// The resource description.
        /// </summary>
        /// <example>A detailed description of the resource.</example>
        public string Description { get; init; }

        /// <summary>
        /// Additional details (if requested).
        /// TODO: Add additional properties as needed.
        /// </summary>
        /// <example>Extended metadata for the resource.</example>
        public string AdditionalDetails { get; init; }
    }
}
