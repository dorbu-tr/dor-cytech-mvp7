namespace dor-ctyech-mvp7.Infrastructure.Providers.Dto.Responses
{
    /// <summary>
    /// Response DTO from external API for getting resource detail.
    /// TODO: Rename and update to match your actual external API response.
    /// </summary>
    public sealed class GetExampleResourceDetailResponse
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The resource name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The resource description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Additional details.
        /// TODO: Add properties as needed for your API.
        /// </summary>
        public string Details { get; set; }
    }
}
