using System.Collections.Generic;
using System.Threading.Tasks;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Documents;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Parameters;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Interfaces
{
    /// <summary>
    /// EXAMPLE: Repository interface for Cosmos DB document operations.
    /// Methods accept a single Parameters class — NOT multiple primitive parameters.
    /// TODO: Replace with your actual repository interface.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public interface IExampleRepository
    {
        /// <summary>
        /// Gets a document by ID.
        /// </summary>
        Task<ExampleDocument> GetByIdAsync(GetExampleByIdParameters parameters);

        /// <summary>
        /// Creates a new document.
        /// </summary>
        Task<ExampleDocument> CreateAsync(ExampleDocument document);

        /// <summary>
        /// Queries documents by GCID.
        /// </summary>
        Task<List<ExampleDocument>> GetByGcidAsync(GetExamplesByGcidParameters parameters);
    }
}
