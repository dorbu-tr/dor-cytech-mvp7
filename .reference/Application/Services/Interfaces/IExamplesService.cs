using System.Threading.Tasks;
using dor-ctyech-mvp7.Application.Dto.Parameters;
using dor-ctyech-mvp7.Application.Dto.Results;

namespace dor-ctyech-mvp7.Application.Services.Interfaces
{
    /// <summary>
    /// EXAMPLE: Service interface demonstrating all patterns.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// TODO: Replace with your actual service interface following these patterns.
    /// </summary>
    public interface IExamplesService
    {
        #region Basic CRUD

        /// <summary>
        /// Gets all resources for the authenticated user.
        /// </summary>
        Task<GetResourcesResult> GetResourcesAsync(GetResourcesParameters parameters);

        /// <summary>
        /// Gets details for a specific resource.
        /// </summary>
        Task<GetResourceDetailResult> GetResourceDetailAsync(GetResourceDetailParameters parameters);

        /// <summary>
        /// Creates a new resource.
        /// </summary>
        Task<CreateResourceResult> CreateResourceAsync(CreateResourceParameters parameters);

        /// <summary>
        /// Updates an existing resource.
        /// </summary>
        Task<UpdateResourceResult> UpdateResourceAsync(UpdateResourceParameters parameters);

        /// <summary>
        /// Deletes a resource.
        /// </summary>
        Task DeleteResourceAsync(DeleteResourceParameters parameters);

        #endregion

        #region API Key Authentication

        /// <summary>
        /// EXAMPLE: Synchronous method — reads from static cache, no I/O.
        /// Uses ExecuteAction (sync) instead of ExecuteActionAsync.
        /// Use this pattern when the method body has NO await calls (e.g., cache reads, in-memory computations).
        /// </summary>
        GetResourceSummaryResult GetResourceSummary(GetResourceSummaryParameters parameters);

        #endregion

        #region Pagination

        /// <summary>
        /// Gets items with cursor-based pagination.
        /// </summary>
        Task<GetExampleItemsCursorResult> GetItemsWithCursorAsync(GetExampleItemsCursorParameters parameters);

        /// <summary>
        /// Gets items with offset-based pagination.
        /// </summary>
        Task<GetExampleItemsOffsetResult> GetItemsWithOffsetAsync(GetExampleItemsOffsetParameters parameters);

        #endregion
    }
}
