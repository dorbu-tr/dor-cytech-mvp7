using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Monitoring.Concrete;
using eToro.Infrastructure.Monitoring.Enumerations;
using eToro.Infrastructure.Providers.DocumentDb.Cosmos.Interfaces;
using Microsoft.Azure.Cosmos;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Documents;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Parameters;
using dor-ctyech-mvp7.Infrastructure.Repositories.Interfaces;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Concrete
{
    /// <summary>
    /// EXAMPLE: Repository implementation using ICosmosProvider for Cosmos DB operations.
    /// Demonstrates: Get, Create, and parameterized SQL queries.
    /// Methods accept a single Parameters class — NOT multiple primitive parameters.
    /// TODO: Replace with your actual repository implementation.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class ExampleRepository : IExampleRepository
    {
        private const string CollectionId = "examples";

        private readonly ICosmosProvider _cosmosProvider;
        private readonly MonitorWrapper _monitorWrapper;

        public ExampleRepository(ICosmosProvider cosmosProvider, IMonitor monitor)
        {
            _cosmosProvider = cosmosProvider;
            _monitorWrapper = new MonitorWrapper(monitor, ComponentType.DatabaseRepository, nameof(ExampleRepository));
        }

        /// <inheritdoc />
        public async Task<ExampleDocument> GetByIdAsync(GetExampleByIdParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                var response = await _cosmosProvider.GetAsync<ExampleDocument>(
                    CollectionId,
                    parameters.DocumentId,
                    new PartitionKey(parameters.DocumentId));

                monitorData.Logs.RequestCharge = response.RequestCharge;
                return response.Document;
            }, new { parameters.DocumentId }, catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<ExampleDocument> CreateAsync(ExampleDocument document)
        {
            return await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                var response = await _cosmosProvider.CreateAsync(
                    CollectionId,
                    document,
                    new PartitionKey(document.Id));

                monitorData.Logs.RequestCharge = response.RequestCharge;
                return response.Document;
            }, new { document.Id }, catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<List<ExampleDocument>> GetByGcidAsync(GetExamplesByGcidParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                const string query = "SELECT * FROM c WHERE c.createdByGcid = @gcid";
                var queryParameters = new Dictionary<string, object> { ["@gcid"] = parameters.Gcid };

                var asyncEnumerator = _cosmosProvider.QueryDocumentsAsync<ExampleDocument>(
                    CollectionId,
                    query,
                    queryParameters).GetAsyncEnumerator();

                double requestCharge = 0;
                var documents = new List<ExampleDocument>();

                while (await asyncEnumerator.MoveNextAsync())
                {
                    requestCharge += asyncEnumerator.Current.RequestCharge;

                    if (asyncEnumerator.Current.Documents.Any())
                        documents.AddRange(asyncEnumerator.Current.Documents);
                }

                monitorData.Logs.RequestCharge = requestCharge;
                monitorData.Logs.DocumentCount = documents.Count;
                return documents;
            }, new { parameters.Gcid }, catchExceptions: false);
        }
    }
}
