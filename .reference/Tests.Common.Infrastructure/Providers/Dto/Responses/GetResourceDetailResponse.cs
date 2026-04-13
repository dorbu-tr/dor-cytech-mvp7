namespace dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Dto.Responses
{
    /// <summary>
    /// Test response DTO for getting resource details.
    /// </summary>
    public sealed class GetResourceDetailResponse
    {
        public string ResourceId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string AdditionalDetails { get; set; }
    }
}
