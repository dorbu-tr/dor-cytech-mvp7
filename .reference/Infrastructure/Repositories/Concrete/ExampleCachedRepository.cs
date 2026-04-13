using System;
using System.Threading.Tasks;
using eToro.Infrastructure.Caching.Core.Entities;
using eToro.Infrastructure.Caching.InMemory.Interfaces;
using eToro.Infrastructure.Caching.Redis.Interfaces;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Monitoring.Concrete;
using eToro.Infrastructure.Monitoring.Enumerations;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;
using dor-ctyech-mvp7.Infrastructure.Repositories.Interfaces;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Concrete
{
    /// <summary>
    /// EXAMPLE: Two-tier cached repository — InMemory (L1) then Redis (L2).
    /// Pattern from infrastructure-bootstrap: check in-memory first, then Redis, then fall back to source.
    /// Injects IInMemoryCacheRepository and IRedisCacheRepository directly (no wrapper).
    /// TODO: Replace with your actual cached repository.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class ExampleCachedRepository : IExampleCachedRepository
    {
        private readonly IInMemoryCacheRepository<string> _inMemoryCache;
        private readonly IRedisCacheRepository<string> _redisCache;
        private readonly IConfigurationProvider _configurationProvider;
        private readonly IMonitorWrapper _monitorWrapper;

        public ExampleCachedRepository(
            IInMemoryCacheRepository<string> inMemoryCache,
            IRedisCacheRepository<string> redisCache,
            IConfigurationProvider configurationProvider,
            IMonitor monitor)
        {
            _inMemoryCache = inMemoryCache;
            _redisCache = redisCache;
            _configurationProvider = configurationProvider;
            _monitorWrapper = new MonitorWrapper(monitor, ComponentType.DatabaseRepository, nameof(ExampleCachedRepository));
        }

        /// <inheritdoc />
        public async Task<string> GetAsync(string key)
        {
            var value = _inMemoryCache.Get(key);
            if (value != null)
                return value;

            try
            {
                value = await _redisCache.GetAsync(key);

                if (value != null)
                    SetInMemory(key, value);
            }
            catch (Exception ex)
            {
                _monitorWrapper.Logger.Error("Error getting from Redis cache", ex);
            }

            return value;
        }

        /// <inheritdoc />
        public async Task SetAsync(string key, string value)
        {
            SetInMemory(key, value);

            try
            {
                await _redisCache.AddAsync(key, value, new ExpirationPolicy
                {
                    AbsoluteExpirationInSecondsAccessor = () =>
                        _configurationProvider.ExampleRedis.AbsoluteExpirationInSeconds
                });
            }
            catch (Exception ex)
            {
                _monitorWrapper.Logger.Error("Error setting to Redis cache", ex);
            }
        }

        private void SetInMemory(string key, string value)
        {
            _inMemoryCache.Add(key, value, new ExpirationPolicy
            {
                AbsoluteExpirationInSecondsAccessor = () =>
                    _configurationProvider.ExampleInMemoryCache.AbsoluteExpirationInSeconds
            });
        }
    }
}
