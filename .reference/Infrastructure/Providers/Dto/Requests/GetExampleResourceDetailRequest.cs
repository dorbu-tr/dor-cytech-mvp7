namespace dor-ctyech-mvp7.Infrastructure.Providers.Dto.Requests
{
    /// <summary>
    /// Request DTO for getting resource detail from external API.
    /// TODO: Rename and update for your actual external API.
    /// </summary>
    public sealed class GetExampleResourceDetailRequest
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        public string ResourceId { get; init; }

        /// <summary>
        /// The authorization token.
        /// </summary>
        public string AuthorizationToken { get; init; }
    }
}
