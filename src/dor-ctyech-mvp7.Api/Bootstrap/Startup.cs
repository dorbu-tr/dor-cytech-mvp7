using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace dor-ctyech-mvp7.Api.Bootstrap
{
    public sealed class Startup 
    {
        #region Fields

        private readonly Bootstrapper _bootstrapper = new();

        #endregion

        #region Methods

        public void ConfigureServices(IServiceCollection services)
        {
            _bootstrapper.ConfigureServicesAsync(services).GetAwaiter().GetResult();
        }

        public void Configure(IApplicationBuilder app, IHostApplicationLifetime hostApplicationLifetime)
        {
            _bootstrapper.ConfigureAsync(app, hostApplicationLifetime).GetAwaiter().GetResult();
        }

        #endregion
    }
}
