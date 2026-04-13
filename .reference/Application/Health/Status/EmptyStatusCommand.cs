using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Enumerations;
using eToro.Infrastructure.Monitoring.Health.Interfaces;

namespace dor-ctyech-mvp7.Application.Health.Status
{
    /// <summary>
    /// Empty status command required by the monitoring infrastructure.
    /// Ensures the status system has at least one command registered.
    /// </summary>
    public sealed class EmptyStatusCommand : IStatusCommand
    {
        public DependencyType DependencyType => DependencyType.Other;

        public string DependencyName => nameof(EmptyStatusCommand);

        public int CacheResultInSeconds => 30;

        public bool IsMandatory => true;

        public Task<object> ExecuteAsync()
        {
            return Task.FromResult(new object());
        }
    }
}
