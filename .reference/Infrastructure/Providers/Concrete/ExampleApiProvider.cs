using System.Collections.Generic;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Providers.Rest.Entities;
using Newtonsoft.Json;
using dor-ctyech-mvp7.Infrastructure.Providers.Abstract;
using dor-ctyech-mvp7.Infrastructure.Providers.Dto.Requests;
using dor-ctyech-mvp7.Infrastructure.Providers.Dto.Responses;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Concrete
{
    /// <summary>
    /// Provider implementation for Example external API.
    /// TODO: Rename to match your actual external API (e.g., PaymentApiProvider).
    /// </summary>
    public sealed class ExampleApiProvider : PolicyRestProviderBase, IExampleApiProvider
    {
        private const string ApiName = "ExampleApi";
        private const string RoutePrefix = "api/v1";

        private readonly IConfigurationProvider _configurationProvider;

        public ExampleApiProvider(
            IConfigurationProvider configurationProvider,
            IMonitor monitor)
            : base(
                monitor,
                configurationProvider,
                ApiName,
                configurationProvider.ExampleApi.CircuitBreakerMaxErrorsAllowedInARow,
                configurationProvider.ExampleApi.CircuitBreakerDurationOfBreakInMs)
        {
            _configurationProvider = configurationProvider;
        }

        public override string Name => ApiName;

        public override bool IsMandatory => true;

        protected override string BaseUrl => _configurationProvider.ExampleApi.BaseUrl;

        protected override int TimeoutInMs => _configurationProvider.ExampleApi.TimeoutInMs;

        protected override string CircuitBreakerMaxErrorsAllowedInARowCcmKey =>
            ExampleApi.CircuitBreakerMaxErrorsAllowedInARowCcmKey;

        protected override string CircuitBreakerDurationOfBreakInMsCcmKey =>
            ExampleApi.CircuitBreakerDurationOfBreakInMsCcmKey;

        /// <inheritdoc />
        public async Task<GetExampleResourcesResponse> GetResourcesAsync(GetExampleResourcesRequest request)
        {
            return await MonitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                // TODO: Update the route and parameters for your actual API
                var restRequest = new RestRequest(HttpMethod.Get, $"{RoutePrefix}/resources", nameof(GetResourcesAsync))
                {
                    LogAdditionalData = new { Request = request },
                    Headers = BuildAuthHeaders(request.AuthorizationToken)
                };

                var response = await SendRequestGetResponseWithPolicyAsync<GetExampleResourcesResponse>(restRequest);
                monitorData.Logs.Response = response.Content;
                return response.Content;

            }, new { Request = request }, catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<GetExampleResourceDetailResponse> GetResourceDetailAsync(GetExampleResourceDetailRequest request)
        {
            return await MonitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                // TODO: Update the route and parameters for your actual API
                var restRequest = new RestRequest(HttpMethod.Get, $"{RoutePrefix}/resources/{request.ResourceId}", nameof(GetResourceDetailAsync))
                {
                    LogAdditionalData = new { Request = request },
                    Headers = BuildAuthHeaders(request.AuthorizationToken)
                };

                var response = await SendRequestGetResponseWithPolicyAsync<GetExampleResourceDetailResponse>(restRequest);
                monitorData.Logs.Response = response.Content;
                return response.Content;

            }, new { Request = request }, catchExceptions: false);
        }

        /// <inheritdoc />
        public async Task<CreateExampleResourceResponse> CreateResourceAsync(CreateExampleResourceRequest request)
        {
            return await MonitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                // TODO: Update the route and payload for your actual API
                var payload = new { name = request.Name, description = request.Description };

                var restRequest = new RestRequest(HttpMethod.Post, $"{RoutePrefix}/resources", nameof(CreateResourceAsync))
                {
                    Body = new StringContent(
                        JsonConvert.SerializeObject(payload),
                        Encoding.UTF8,
                        MediaTypeNames.Application.Json),
                    LogAdditionalData = new { Request = request },
                    Headers = BuildAuthHeaders(request.AuthorizationToken)
                };

                var response = await SendRequestGetResponseWithPolicyAsync<CreateExampleResourceResponse>(restRequest);
                monitorData.Logs.Response = response.Content;
                return response.Content;

            }, new { Request = request }, catchExceptions: false);
        }

        private static Dictionary<string, string> BuildAuthHeaders(string authorizationToken)
        {
            return new Dictionary<string, string>
            {
                ["Authorization"] = authorizationToken
            };
        }
    }
}
