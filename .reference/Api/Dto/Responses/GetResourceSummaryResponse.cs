namespace dor-ctyech-mvp7.Api.Dto.Responses
{
    /// <summary>
    /// EXAMPLE: Response DTO for an API key-protected endpoint.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class GetResourceSummaryResponse
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        /// <example>resource-001</example>
        public string ResourceId { get; init; }

        /// <summary>
        /// The resource name.
        /// </summary>
        /// <example>Example Resource</example>
        public string Name { get; init; }

        /// <summary>
        /// Summary status of the resource.
        /// </summary>
        /// <example>Active</example>
        public string Status { get; init; }
    }
}
