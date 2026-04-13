using System.Threading.Tasks;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Interfaces
{
    /// <summary>
    /// EXAMPLE: Cached repository interface using two-tier caching (InMemory L1 → Redis L2).
    /// Demonstrates IInMemoryCacheRepository + IRedisCacheRepository pattern.
    /// TODO: Replace with your actual cached repository interface.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public interface IExampleCachedRepository
    {
        /// <summary>
        /// Gets a value by key, checking InMemory (L1) → Redis (L2) in order.
        /// </summary>
        Task<string> GetAsync(string key);

        /// <summary>
        /// Sets a value in both InMemory and Redis caches.
        /// </summary>
        Task SetAsync(string key, string value);
    }
}
