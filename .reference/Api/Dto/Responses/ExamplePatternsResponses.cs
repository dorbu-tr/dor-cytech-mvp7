using System.Collections.Generic;

namespace dor-ctyech-mvp7.Api.Dto.Responses
{
    #region POST Response

    /// <summary>
    /// EXAMPLE: Response for resource creation.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class CreateResourceResponse
    {
        /// <summary>
        /// The ID of the newly created resource.
        /// </summary>
        public string ResourceId { get; set; }

        /// <summary>
        /// The name of the created resource.
        /// </summary>
        public string Name { get; set; }
    }

    #endregion

    #region Pagination Responses

    public sealed class GetExampleItemsCursorResponse
    {
        public IReadOnlyList<ExampleItem> Items { get; init; }
        public CursorPaginationMetadata Pagination { get; init; }
    }

    public sealed class GetExampleItemsOffsetResponse
    {
        public IReadOnlyList<ExampleItem> Items { get; init; }
        public OffsetPaginationMetadata Pagination { get; init; }
    }

    public sealed class CursorPaginationMetadata
    {
        public int PageSize { get; init; }
        public string NextPageToken { get; init; }
        public bool HasNext { get; init; }  // REQUIRED per constitution
    }

    public sealed class OffsetPaginationMetadata
    {
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public bool HasNext { get; init; }  // REQUIRED per constitution
    }

    public sealed class ExampleItem
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
    }

    #endregion
}
