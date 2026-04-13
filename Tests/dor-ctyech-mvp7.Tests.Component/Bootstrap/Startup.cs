using eToro.Infrastructure.Tests.Component;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace dor-ctyech-mvp7.Tests.Component.Bootstrap
{
    /// <summary>
    /// Test startup that implements IStartup for component tests.
    /// </summary>
    public class Startup : IStartup
    {
        #region Fields

        private readonly ComponentTestBootstrapper _bootstrapper = new();

        #endregion

        #region Methods

        public void ConfigureServices(IServiceCollection services)
        {
            _bootstrapper.ConfigureServicesAsync(services).GetAwaiter().GetResult();
        }

        public void Configure(IApplicationBuilder app)
        {
            _bootstrapper.ConfigureAsync(app, null).GetAwaiter().GetResult();
        }

        #endregion
    }
}
