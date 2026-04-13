namespace dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Dto.Responses
{
    /// <summary>
    /// Test response DTO for getting resources.
    /// </summary>
    public sealed class GetResourcesResponse
    {
        public List<ResourceItem> Resources { get; set; }
    }

    public sealed class ResourceItem
    {
        public string ResourceId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
