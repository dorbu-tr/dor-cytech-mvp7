namespace dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Dto.Responses
{
    /// <summary>
    /// EXAMPLE: Test response DTO for an API key-protected endpoint.
    /// </summary>
    public sealed class GetResourceSummaryResponse
    {
        public string ResourceId { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }
}
