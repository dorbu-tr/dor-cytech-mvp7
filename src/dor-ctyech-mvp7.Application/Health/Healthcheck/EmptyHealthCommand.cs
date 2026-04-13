using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Enumerations;
using eToro.Infrastructure.Monitoring.Health.Interfaces;

namespace dor-ctyech-mvp7.Application.Health.Healthcheck
{
    /// <summary>
    /// Empty healthcheck command required by the monitoring infrastructure.
    /// This ensures the healthcheck system has at least one command registered.
    /// </summary>
    public sealed class EmptyHealthCommand : IHealthcheckCommand
    {
        #region Properties

        public DependencyType DependencyType => DependencyType.Other;

        public string DependencyName => nameof(EmptyHealthCommand);

        public int CacheResultInSeconds => 60;

        public bool IsMandatory => true;

        #endregion

        #region Methods

        public Task<object> ExecuteAsync()
        {
            return Task.FromResult((object)new { });
        }

        #endregion
    }
}
