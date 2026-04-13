using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Static.Caching;
using dor-ctyech-mvp7.Application.Cache;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Application.Jobs.Concrete
{
    /// <summary>
    /// TODO: Rename this class to match your cached data (e.g., ProductMetadataCacheLoaderJob).
    /// 
    /// Static cache loader job for metadata from an external API.
    /// Loads and refreshes data based on configuration interval.
    /// 
    /// Key points:
    /// 1. Inherits from StaticCacheLoaderJob&lt;TCache&gt;
    /// 2. ShouldWaitOnStartup - set to true to ensure cache is populated before API is ready
    /// 3. RefreshDataInterval - how often to refresh (from configuration)
    /// 4. Order - execution order when multiple caches depend on each other (0 = first)
    /// 5. GetDataAsync - the actual data fetching logic
    /// 
    /// Registration in Bootstrapper:
    /// <code>
    /// private static void RegisterJobs(IServiceCollection services)
    /// {
    ///     services.AddStaticCacheLoaderJob&lt;ExampleMetadataCacheLoaderJob, ExampleMetadataCache&gt;();
    /// }
    /// </code>
    /// 
    /// Startup in PostInitializeAsync:
    /// <code>
    /// protected virtual async Task PostInitializeAsync(IApplicationBuilder app)
    /// {
    ///     await app.ApplicationServices.UseStaticCacheLoaderJobsAsync();
    /// }
    /// </code>
    /// </summary>
    public sealed class ExampleMetadataCacheLoaderJob : StaticCacheLoaderJob<ExampleMetadataCache>
    {
        private readonly IExampleApiProvider _exampleApiProvider;
        private readonly IConfigurationProvider _configurationProvider;
        private readonly IStaticCacheRepository _staticCacheRepository;

        public ExampleMetadataCacheLoaderJob(
            IMonitor monitor,
            IStaticCacheRepository staticCacheRepository,
            IExampleApiProvider exampleApiProvider,
            IConfigurationProvider configurationProvider)
            : base(monitor, staticCacheRepository)
        {
            _exampleApiProvider = exampleApiProvider;
            _configurationProvider = configurationProvider;
            _staticCacheRepository = staticCacheRepository;
        }

        /// <summary>
        /// Wait for first successful load on startup to ensure cache is populated.
        /// Set to true for critical caches that the API depends on.
        /// </summary>
        public override bool ShouldWaitOnStartup => true;

        /// <summary>
        /// Refresh interval from configuration.
        /// TODO: Add configuration property like Service.MetadataCacheRefreshIntervalMinutes
        /// </summary>
        protected override TimeSpan RefreshDataInterval => 
            TimeSpan.FromMinutes(_configurationProvider.Service.ExampleCacheRefreshIntervalMinutes);

        /// <summary>
        /// Order of execution. Use 0 for independent caches.
        /// Use higher values for caches that depend on other caches.
        /// Example: CryptoMetadataCache (order 0) -> InstrumentMetadataCache (order 1)
        /// </summary>
        public override int Order => 0;

        /// <summary>
        /// Fetches data from external API and builds the cache with all lookup indexes.
        /// 
        /// IMPORTANT — Build ALL lookup dictionaries here at load time, NOT at query time:
        /// 1. Primary key index: ItemById for O(1) lookup by unique identifier
        /// 2. Reverse indexes: When items contain list properties that represent relationships
        ///    (e.g., CategoryIds, OwnerIds, AdminGcids), build a reverse-index dictionary so
        ///    consumers get O(1) lookups instead of O(N) scans with LINQ .Where() filters.
        ///    
        /// The cache is rebuilt on each refresh, so the one-time cost of building indexes
        /// is amortized over thousands of read requests between refreshes.
        /// </summary>
        /// <summary>
        /// ETag-based polling optimization.
        /// Tracks the last ETag from the provider response. When the provider returns 304 Not Modified,
        /// GetDataAsync returns the existing cache (no processing or allocation).
        /// </summary>
        private string _lastETag;

        protected override async Task<ExampleMetadataCache> GetDataAsync()
        {
            // TODO: Replace with your actual API call, passing _lastETag for conditional request
            // var response = await _exampleApiProvider.GetMetadataAsync(_lastETag);
            //
            // ETag-based 304 Not Modified pattern:
            // if (response == null)
            //     return _staticCacheRepository.Get<ExampleMetadataCache>();
            //
            // _lastETag = response.ETag;

            var items = new List<ExampleItem>
            {
                new("1", "Item 1", "Description 1", new List<string> { "catA", "catB" }),
                new("2", "Item 2", "Description 2", new List<string> { "catB", "catC" })
            };

            var itemById = items.ToDictionary(i => i.Id, i => i);
            var categoryToItems = BuildReverseIndex(items);

            return new ExampleMetadataCache(items, itemById, categoryToItems);
        }

        /// <summary>
        /// Builds a reverse-index dictionary for a many-to-many relationship.
        /// Each item has a list of CategoryIds; this inverts that into Category → Items[].
        /// Apply this pattern whenever items have list properties used for filtering.
        /// </summary>
        private static IReadOnlyDictionary<string, IReadOnlyList<ExampleItem>> BuildReverseIndex(
            List<ExampleItem> items)
        {
            var index = new Dictionary<string, List<ExampleItem>>();

            foreach (var item in items)
            {
                if (item.CategoryIds == null)
                    continue;

                foreach (var categoryId in item.CategoryIds)
                {
                    if (!index.TryGetValue(categoryId, out var list))
                    {
                        list = new List<ExampleItem>();
                        index[categoryId] = list;
                    }

                    list.Add(item);
                }
            }

            return index.ToDictionary(
                kvp => kvp.Key,
                kvp => (IReadOnlyList<ExampleItem>)kvp.Value);
        }
    }
}
