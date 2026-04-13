namespace dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Dto.Requests
{
    /// <summary>
    /// Test request DTO for getting resource details.
    /// Note: Uses same name as API request, namespace distinguishes it.
    /// </summary>
    public sealed class GetResourceDetailRequest
    {
        public GetResourceDetailRequest(string resourceId, bool includeDetails = false)
        {
            ResourceId = resourceId;
            IncludeDetails = includeDetails;
        }

        public string ResourceId { get; }
        public bool IncludeDetails { get; }
    }
}
