using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Enumerations;
using eToro.Infrastructure.Monitoring.Health.Interfaces;

namespace dor-ctyech-mvp7.Application.Health.Healthcheck
{
    /// <summary>
    /// Empty healthcheck command required by the monitoring infrastructure.
    /// Ensures the healthcheck system has at least one command registered.
    /// REST providers registered via AddRestProvider&lt;&gt;() have their health commands auto-registered
    /// — do NOT create manual health commands for REST providers.
    /// </summary>
    public sealed class EmptyHealthCommand : IHealthcheckCommand
    {
        public DependencyType DependencyType => DependencyType.Other;

        public string DependencyName => nameof(EmptyHealthCommand);

        public int CacheResultInSeconds => 60;

        public bool IsMandatory => true;

        public Task<object> ExecuteAsync()
        {
            return Task.FromResult((object)new { });
        }
    }
}
