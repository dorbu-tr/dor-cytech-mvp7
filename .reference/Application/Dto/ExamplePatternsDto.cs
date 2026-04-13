using System.Collections.Generic;

namespace dor-ctyech-mvp7.Application.Dto
{
    /// <summary>
    /// EXAMPLE: DTOs for pagination patterns.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>

    #region Data

    namespace Data
    {
        public sealed class ExampleItemData
        {
            public int Id { get; init; }
            public string Name { get; init; }
            public string Description { get; init; }
        }
    }

    #endregion

    #region Parameters

    namespace Parameters
    {
        public sealed class CreateResourceParameters
        {
            public int Gcid { get; init; }
            public string Name { get; init; }
            public string Description { get; init; }
        }

        public sealed class GetExampleItemsCursorParameters
        {
            public string AuthorizationToken { get; init; }
            public int PageSize { get; init; }
            public string PageToken { get; init; }
        }

        public sealed class GetExampleItemsOffsetParameters
        {
            public string AuthorizationToken { get; init; }
            public int Page { get; init; }
            public int PageSize { get; init; }
        }
    }

    #endregion

    #region Results

    namespace Results
    {
        public sealed class CreateResourceResult
        {
            public string ResourceId { get; init; }
            public string Name { get; init; }
        }

        public sealed class GetExampleItemsCursorResult
        {
            public IReadOnlyList<Data.ExampleItemData> Items { get; init; }
            public string NextPageToken { get; init; }
            public bool HasNext { get; init; }
        }

        public sealed class GetExampleItemsOffsetResult
        {
            public IReadOnlyList<Data.ExampleItemData> Items { get; init; }
            public int TotalCount { get; init; }
            public bool HasNext { get; init; }
        }

    }

    #endregion
}
