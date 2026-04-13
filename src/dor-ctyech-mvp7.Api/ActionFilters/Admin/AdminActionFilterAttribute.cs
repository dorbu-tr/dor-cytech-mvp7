using System;
using System.Linq;
using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Abstract;
using dor-ctyech-mvp7.Api.Exceptions;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace dor-ctyech-mvp7.Api.ActionFilters.Admin
{
    /// <summary>
    /// EXAMPLE: Action filter that validates the X-Api-Key header against configured admin secret keys.
    /// Use on controller actions called by backend services (instead of [Authentication] for STS tokens).
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// TODO: Rename namespace to match your project.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
    public class AdminActionFilterAttribute : ActionFilterAttribute
    {
        private const string ApiKeyHeaderName = "X-Api-Key";

        private static IConfigurationProvider _configurationProvider;
        private static IMonitor _monitor;

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            _configurationProvider ??= context.HttpContext.RequestServices.GetRequiredService<IConfigurationProvider>();
            _monitor ??= context.HttpContext.RequestServices.GetRequiredService<IMonitor>();

            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKeyHeaderValues) || !apiKeyHeaderValues.Any())
                throw new InvalidAdminSecretKeyException();

            var secret = _configurationProvider.Admin.SecretKeys.FirstOrDefault(x => x.Key == apiKeyHeaderValues.FirstOrDefault());

            if (secret == null)
                throw new InvalidAdminSecretKeyException();

            _monitor.Context.TrySetProperty("ApiKeyService", secret.Service);

            await next();
        }
    }
}
