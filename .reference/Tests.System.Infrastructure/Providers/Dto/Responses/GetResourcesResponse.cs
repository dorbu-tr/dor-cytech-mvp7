namespace dor-ctyech-mvp7.Tests.System.Infrastructure.Providers.Dto.Responses
{
    public sealed class GetResourcesResponse
    {
        public List<ResourceItem> Resources { get; set; }
    }

    public sealed class ResourceItem
    {
        public string ResourceId { get; set; }
        public string Name { get; set; }
    }
}
