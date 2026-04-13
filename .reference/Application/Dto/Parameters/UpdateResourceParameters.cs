namespace dor-ctyech-mvp7.Application.Dto.Parameters
{
    public sealed class UpdateResourceParameters
    {
        public int Gcid { get; init; }
        public string ResourceId { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
    }
}
