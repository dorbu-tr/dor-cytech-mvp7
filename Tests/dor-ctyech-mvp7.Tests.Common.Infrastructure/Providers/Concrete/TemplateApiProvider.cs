using System.Net;
using System.Net.Mime;
using System.Text;
using eToro.Infrastructure.Auth.Sts.Entities.Response;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Providers.Rest;
using eToro.Infrastructure.Providers.Rest.Entities;
using Newtonsoft.Json;
using dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Concrete
{
    /// <summary>
    /// Test API provider implementation for Template API.
    /// Supports both component tests (with HttpClient) and system tests (with base URL).
    /// TODO: Rename to match your API (e.g., OrdersApiProvider).
    /// </summary>
    public sealed class TemplateApiProvider : RestProviderBase, ITemplateApiProvider
    {
        private const string RoutePrefix = "api/v1";
        private const string MockedValidateResponseHeader = "X-STS-MOCKED-VALIDATE-RESPONSE";
        private const string ApiKeyHeaderName = "X-Api-Key";
        private const int DefaultMockGcid = 12345678;

        /// <summary>
        /// Creates a new instance for system tests using base URL.
        /// </summary>
        public TemplateApiProvider(IMonitor monitor, string baseUrl)
            : base(monitor)
        {
            BaseUrl = baseUrl;
        }

        /// <summary>
        /// Creates a new instance for component tests using HttpClient from test server.
        /// </summary>
        public TemplateApiProvider(IMonitor monitor, HttpClient httpClient)
            : base(httpClient, monitor)
        {
        }

        public override string Name => nameof(TemplateApiProvider);

        public override bool IsMandatory => false;

        protected override string BaseUrl { get; }

        protected override int TimeoutInMs => 30000;

        // TODO: Add your API test methods here. See .reference/ for patterns.

        private static Dictionary<string, string> BuildAuthHeaders(string accessToken = null, int? mockGcid = null)
        {
            var headers = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(accessToken))
            {
                headers["Authorization"] = accessToken;
            }
            else
            {
                var validateResponse = new ValidateResponse
                {
                    Gcid = mockGcid ?? DefaultMockGcid,
                    StatusCode = HttpStatusCode.OK
                };
                var encodedResponse = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(validateResponse)));

                headers["Authorization"] = encodedResponse;
                headers[MockedValidateResponseHeader] = encodedResponse;
            }

            return headers;
        }
    }
}
