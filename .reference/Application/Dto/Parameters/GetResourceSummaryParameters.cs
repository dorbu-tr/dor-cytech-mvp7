namespace dor-ctyech-mvp7.Application.Dto.Parameters
{
    /// <summary>
    /// EXAMPLE: Parameters for an API key-protected service method.
    /// Note: No AuthorizationToken or Gcid — backend-to-backend endpoints don't have STS context.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class GetResourceSummaryParameters
    {
        public string ResourceId { get; init; }
    }
}
