using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Monitoring.Concrete;
using eToro.Infrastructure.Monitoring.Enumerations;
using dor-ctyech-mvp7.Application.Dto.Data;
using dor-ctyech-mvp7.Application.Dto.Parameters;
using dor-ctyech-mvp7.Application.Dto.Results;
using dor-ctyech-mvp7.Application.Exceptions;
using dor-ctyech-mvp7.Application.Services.Interfaces;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Application.Services.Concrete
{
    /// <summary>
    /// EXAMPLE: Service demonstrating all patterns (CRUD, pagination).
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// TODO: Replace with your actual service following these patterns.
    /// </summary>
    public sealed class ExamplesService : IExamplesService
    {
        private readonly IMonitorWrapper _monitorWrapper;
        private readonly IExampleApiProvider _exampleApiProvider;
        private readonly IConfigurationProvider _configurationProvider;

        // Sample data for pagination examples
        private static readonly List<ExampleItemData> SampleItems = Enumerable
            .Range(1, 250)
            .Select(i => new ExampleItemData { Id = i, Name = $"Item {i}", Description = $"Description {i}" })
            .ToList();

        public ExamplesService(
            IExampleApiProvider exampleApiProvider,
            IConfigurationProvider configurationProvider,
            IMonitor monitor)
        {
            _exampleApiProvider = exampleApiProvider;
            _configurationProvider = configurationProvider;
            _monitorWrapper = new MonitorWrapper(monitor, ComponentType.Service, nameof(ExamplesService));
        }

        #region Basic CRUD

        /// <inheritdoc />
        public async Task<GetResourcesResult> GetResourcesAsync(GetResourcesParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(
                async monitorData =>
                {
                    // TODO: Replace with actual provider call
                    // var response = await _exampleApiProvider.GetResourcesAsync(new GetResourcesRequest
                    // {
                    //     AuthorizationToken = parameters.AuthorizationToken
                    // });

                    // Example: Mock data for template demonstration
                    var resources = new List<ResourceData>
                    {
                        new()
                        {
                            ResourceId = "resource-001",
                            Name = "Example Resource 1",
                            Description = "This is an example resource"
                        },
                        new()
                        {
                            ResourceId = "resource-002",
                            Name = "Example Resource 2",
                            Description = "Another example resource"
                        }
                    };

                    monitorData.Logs.ResourceCount = resources.Count;

                    return new GetResourcesResult { Resources = resources };
                },
                new { parameters.Gcid },
                catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<GetResourceDetailResult> GetResourceDetailAsync(GetResourceDetailParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(
                async monitorData =>
                {
                    // TODO: Replace with actual provider call
                    // var response = await _exampleApiProvider.GetResourceDetailAsync(new GetResourceDetailRequest
                    // {
                    //     ResourceId = parameters.ResourceId,
                    //     AuthorizationToken = parameters.AuthorizationToken
                    // });

                    // Example: Mock resource not found check
                    if (parameters.ResourceId == "not-found")
                    {
                        throw new ResourceNotFoundException(
                            new Dictionary<string, object> { ["ResourceId"] = parameters.ResourceId });
                    }

                    var result = new GetResourceDetailResult
                    {
                        ResourceId = parameters.ResourceId,
                        Name = "Example Resource",
                        Description = "This is an example resource",
                        AdditionalDetails = parameters.IncludeDetails ? "Additional details here" : null
                    };

                    monitorData.Logs.FoundResourceId = result.ResourceId;
                    monitorData.Logs.IncludeDetails = parameters.IncludeDetails;

                    return result;
                },
                new { parameters.ResourceId },
                catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<CreateResourceResult> CreateResourceAsync(CreateResourceParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(
                async monitorData =>
                {
                    var result = new CreateResourceResult
                    {
                        ResourceId = $"resource-{Guid.NewGuid():N}",
                        Name = parameters.Name
                    };

                    monitorData.Logs.CreatedResourceId = result.ResourceId;

                    return result;
                },
                new { parameters.Gcid, parameters.Name },
                catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<UpdateResourceResult> UpdateResourceAsync(UpdateResourceParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(
                async monitorData =>
                {
                    // TODO: Verify resource exists and user owns it (from cache or provider)
                    // var cache = _staticCacheRepository.Get<MyCache>();
                    // if (!cache.ItemById.TryGetValue(parameters.ResourceId, out var existing)
                    //     || !existing.OwnerGcids.Contains(parameters.Gcid))
                    //     throw new ResourceNotFoundException(new Dictionary<string, object>
                    //     {
                    //         ["ResourceId"] = parameters.ResourceId,
                    //         ["Gcid"] = parameters.Gcid
                    //     });

                    var result = new UpdateResourceResult
                    {
                        Resource = new ResourceData
                        {
                            ResourceId = parameters.ResourceId,
                            Name = parameters.Name ?? "Existing Name",
                            Description = parameters.Description ?? "Existing Description"
                        }
                    };

                    monitorData.Logs.ResourceId = parameters.ResourceId;
                    monitorData.Logs.Gcid = parameters.Gcid;

                    return result;
                },
                new { parameters.Gcid, parameters.ResourceId },
                catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task DeleteResourceAsync(DeleteResourceParameters parameters)
        {
            await _monitorWrapper.ExecuteActionAsync(
                async monitorData =>
                {
                    // TODO: Verify resource exists and user owns it, then call provider
                    if (parameters.ResourceId == "not-found")
                        throw new ResourceNotFoundException(
                            new Dictionary<string, object>
                            {
                                ["ResourceId"] = parameters.ResourceId,
                                ["Gcid"] = parameters.Gcid
                            });

                    monitorData.Logs.ResourceId = parameters.ResourceId;
                    monitorData.Logs.Gcid = parameters.Gcid;
                    monitorData.Logs.Deleted = true;

                    return true;
                },
                new { parameters.Gcid, parameters.ResourceId },
                catchExceptions: false);
        }

        #endregion

        #region API Key Authentication

        /// <inheritdoc />
        /// <remarks>
        /// PATTERN: Synchronous service method using ExecuteAction (NOT ExecuteActionAsync).
        /// Use this when the method body performs NO async I/O — e.g., reading from static cache,
        /// in-memory lookups, or computations. Do NOT use async/await or ExecuteActionAsync
        /// just because the interface/controller pattern uses Task elsewhere.
        /// </remarks>
        public GetResourceSummaryResult GetResourceSummary(GetResourceSummaryParameters parameters)
        {
            return _monitorWrapper.ExecuteAction(
                monitorData =>
                {
                    // Example: Read from static cache (sync) instead of calling a provider (async)
                    // var cache = _staticCacheRepository.Get<MyCache>();
                    // var item = cache.ItemById[parameters.ResourceId];

                    if (parameters.ResourceId == "not-found")
                        throw new ResourceNotFoundException(parameters.ResourceId);

                    monitorData.Logs.ResourceId = parameters.ResourceId;

                    return new GetResourceSummaryResult
                    {
                        ResourceId = parameters.ResourceId,
                        Name = "Example Resource",
                        Status = "Active"
                    };
                },
                new { parameters.ResourceId },
                catchExceptions: false);
        }

        #endregion

        #region Pagination

        /// <inheritdoc />
        public async Task<GetExampleItemsCursorResult> GetItemsWithCursorAsync(GetExampleItemsCursorParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(
                async _ =>
                {
                    var startIndex = 0;
                    if (!string.IsNullOrEmpty(parameters.PageToken))
                        startIndex = int.Parse(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(parameters.PageToken)));

                    var items = SampleItems.Skip(startIndex).Take(parameters.PageSize).ToList();
                    var hasNext = startIndex + parameters.PageSize < SampleItems.Count;
                    var nextToken = hasNext ? Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes((startIndex + parameters.PageSize).ToString())) : null;

                    return new GetExampleItemsCursorResult { Items = items, NextPageToken = nextToken, HasNext = hasNext };
                },
                new { parameters.PageSize, HasPageToken = !string.IsNullOrEmpty(parameters.PageToken) },
                catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<GetExampleItemsOffsetResult> GetItemsWithOffsetAsync(GetExampleItemsOffsetParameters parameters)
        {
            return await _monitorWrapper.ExecuteActionAsync(
                async _ =>
                {
                    var skip = (parameters.Page - 1) * parameters.PageSize;
                    var items = SampleItems.Skip(skip).Take(parameters.PageSize).ToList();
                    return new GetExampleItemsOffsetResult
                    {
                        Items = items,
                        TotalCount = SampleItems.Count,
                        HasNext = skip + parameters.PageSize < SampleItems.Count
                    };
                },
                new { parameters.Page, parameters.PageSize },
                catchExceptions: false);
        }

        #endregion
    }
}
