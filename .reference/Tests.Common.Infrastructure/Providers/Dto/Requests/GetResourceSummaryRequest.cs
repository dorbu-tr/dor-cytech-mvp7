namespace dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Dto.Requests
{
    /// <summary>
    /// EXAMPLE: Test request DTO for an API key-protected endpoint.
    /// </summary>
    public sealed class GetResourceSummaryRequest
    {
        public GetResourceSummaryRequest(string resourceId)
        {
            ResourceId = resourceId;
        }

        public string ResourceId { get; }
    }
}
