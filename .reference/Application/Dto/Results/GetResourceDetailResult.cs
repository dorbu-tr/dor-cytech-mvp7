namespace dor-ctyech-mvp7.Application.Dto.Results
{
    /// <summary>
    /// Result for getting resource details.
    /// TODO: Rename and update for your specific use case.
    /// </summary>
    public sealed class GetResourceDetailResult
    {
        /// <summary>
        /// The resource ID.
        /// </summary>
        public string ResourceId { get; init; }

        /// <summary>
        /// The resource name.
        /// </summary>
        public string Name { get; init; }

        /// <summary>
        /// The resource description.
        /// </summary>
        public string Description { get; init; }

        /// <summary>
        /// Additional details (if requested).
        /// </summary>
        public string AdditionalDetails { get; init; }
    }
}
