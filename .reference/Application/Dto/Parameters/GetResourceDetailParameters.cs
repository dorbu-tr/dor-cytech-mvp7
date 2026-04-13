namespace dor-ctyech-mvp7.Application.Dto.Parameters
{
    /// <summary>
    /// Parameters for getting resource details.
    /// TODO: Rename and update for your specific use case.
    /// </summary>
    public sealed class GetResourceDetailParameters
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        public string ResourceId { get; init; }

        /// <summary>
        /// Whether to include additional details.
        /// </summary>
        public bool IncludeDetails { get; init; }

        /// <summary>
        /// The authorization token.
        /// </summary>
        public string AuthorizationToken { get; init; }
    }
}
