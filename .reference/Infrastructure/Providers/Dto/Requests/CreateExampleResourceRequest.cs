namespace dor-ctyech-mvp7.Infrastructure.Providers.Dto.Requests
{
    /// <summary>
    /// Request DTO for creating a resource in external API.
    /// TODO: Rename and update for your actual external API.
    /// </summary>
    public sealed class CreateExampleResourceRequest
    {
        /// <summary>
        /// The resource name.
        /// </summary>
        public string Name { get; init; }

        /// <summary>
        /// The resource description.
        /// </summary>
        public string Description { get; init; }

        /// <summary>
        /// The authorization token.
        /// </summary>
        public string AuthorizationToken { get; init; }
    }
}
