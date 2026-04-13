using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Providers.Rest;
using eToro.Infrastructure.Providers.Rest.Entities;
using dor-ctyech-mvp7.Tests.System.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Tests.System.Infrastructure.Providers.Concrete
{
    /// <summary>
    /// Template API provider implementation for system tests.
    /// TODO: Rename to match your API.
    /// </summary>
    public sealed class TemplateApiProvider : RestProviderBase, ITemplateApiProvider
    {
        private const string RoutePrefix = "api/v1";

        private readonly ISystemTestConfigurationProvider _configurationProvider;

        public TemplateApiProvider(ISystemTestConfigurationProvider configurationProvider, IMonitor monitor)
            : base(monitor)
        {
            _configurationProvider = configurationProvider;
        }

        public override string Name => nameof(TemplateApiProvider);
        public override bool IsMandatory => true;
        protected override string BaseUrl => _configurationProvider.ApiBaseUrl;
        protected override int TimeoutInMs => 30000;

        // TODO: Add your API test methods here. See .reference/ for patterns.
    }
}
