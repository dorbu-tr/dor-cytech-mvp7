using System.Threading;
using System.Threading.Tasks;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Parameters;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Results;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Interfaces
{
    /// <summary>
    /// EXAMPLE: Repository interface for MSSQL database operations using ADO.NET.
    /// Methods accept a single Parameters class and return a Result class.
    /// TODO: Replace with your actual repository interface.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public interface IExampleMssqlRepository
    {
        /// <summary>
        /// Gets a record by ID using a stored procedure.
        /// </summary>
        Task<GetExampleRecordByIdResult> GetByIdAsync(GetExampleRecordByIdParameters parameters, CancellationToken ct = default);

        /// <summary>
        /// Gets all records.
        /// </summary>
        Task<GetAllExampleRecordsResult> GetAllAsync(CancellationToken ct = default);

        /// <summary>
        /// Inserts or updates a record using a stored procedure.
        /// </summary>
        Task UpsertAsync(UpsertExampleRecordParameters parameters, CancellationToken ct = default);
    }
}
