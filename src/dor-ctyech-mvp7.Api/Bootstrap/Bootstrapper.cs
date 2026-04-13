using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Azure.Identity;
using eToro.Infrastructure.CentralConfigurationManager.DependencyInjection.Extensions;
using eToro.Infrastructure.CentralConfigurationManager.Interfaces;
using eToro.Infrastructure.Logging.Abstract;
using eToro.Infrastructure.Logging.Builders;
using eToro.Infrastructure.Logging.Concrete;
using eToro.Infrastructure.Logging.DependencyInjection.Extensions;
using eToro.Infrastructure.Metrics.DependencyInjection.Extensions;
using eToro.Infrastructure.Metrics.Enumerations;
using eToro.Infrastructure.Monitoring.Mvc.DependencyInjection.Extensions;
using eToro.Infrastructure.Providers.Rest.DependencyInjection.Extensions;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Swashbuckle.AspNetCore.SwaggerGen;
using ConfigurationProvider = dor-ctyech-mvp7.Infrastructure.Providers.Concrete.ConfigurationProvider;
using IConfigurationProvider = dor-ctyech-mvp7.Infrastructure.Providers.Interfaces.IConfigurationProvider;

namespace dor-ctyech-mvp7.Api.Bootstrap
{
    public class Bootstrapper
    {
        private ILogger _logger;
        private IConfigurationProvider _configurationProvider;

        public virtual async Task<IMvcBuilder> ConfigureServicesAsync(IServiceCollection services)
        {
            try
            {
                _logger = services.AddLogger();

                var ccm = await AddCcmAsync(services);

                _configurationProvider = AddConfigurationProvider(services, ccm);

                services.ConfigureLogger(options =>
                {
                    AddLoggerAppender(options);

                    options.SetLevelAccessor(() => _configurationProvider.Monitoring.LoggerLevel);
                    options.SetSensitivePropertiesAccessor(() => _configurationProvider.Monitoring.SensitiveProperties);
                    options.ConfigureJsonSerializer(jsonSerializerOptions =>
                    {
                        jsonSerializerOptions.EnumConverterConfiguration.EnableStringEnumConverterAccessor = () => _configurationProvider.Monitoring.EnableStringEnumConverter;
                        jsonSerializerOptions.EnumConverterConfiguration.EnumNamesToExcludeFromStringEnumConverterAccessor = () => _configurationProvider.Monitoring.EnumNamesToExcludeFromStringEnumConverter;
                    });
                });

                services.AddCustomMetrics();

                var mvcBuilder = services.AddMvcMonitor(option => option.EnableEndpointRouting = false)
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                        options.SerializerSettings.Converters.Add(new StringEnumConverter());
                    });

                mvcBuilder.Services.Configure<MvcOptions>(options =>
                {
                    options.AllowEmptyInputInBodyModelBinding = true;
                });

                RegisterDependencies(services);

                if (_configurationProvider.Monitoring.IsDevelopment)
                    AddSwagger(services);

                return mvcBuilder;
            }
            catch (Exception ex)
            {
                if (_logger != null)
                {
                    if (((Logger)_logger).IsInitialized)
                        _logger.Error($"Failed in {nameof(ConfigureServicesAsync)} method", ex, callerClassName: nameof(Bootstrapper));
                    else
                        Logger.LogStartupException(ex);

                    _logger.Dispose();
                }
                else
                {
                    Logger.LogStartupException(ex);
                }

                throw;
            }
        }

        public async Task ConfigureAsync(IApplicationBuilder app, IHostApplicationLifetime hostApplicationLifetime)
        {
            try
            {
                RegisterApplicationLifetimeEvents(hostApplicationLifetime);

                app.UseCustomMetrics(options =>
                {
                    options.SetServer(_configurationProvider.Monitoring.MetricsServer);
                    options.SetPort(_configurationProvider.Monitoring.MetricsPort);
                    options.SetApplicationName(_configurationProvider.Monitoring.ApplicationName);
                    options.SetRegion(_configurationProvider.Monitoring.Region);
                    options.SetFormat(MetricFormat.Metric2);
                });

                app.UseMvcMonitor(_configurationProvider.Monitoring.IsDevelopment, false, options =>
                {
                    options.SetApplicationName(_configurationProvider.Monitoring.ApplicationName);
                    options.SetTeamName(_configurationProvider.Monitoring.TeamName);
                    options.SetRegion(_configurationProvider.Monitoring.Region);
                    options.ConfigureGlobalExceptionHandler(exceptionHandlerOptions =>
                    {
                        exceptionHandlerOptions.ContentLoggingEnabledAccessor = () =>
                            _configurationProvider.Monitoring.IsDevelopment ||
                            _configurationProvider.Monitoring.GlobalExceptionHandlerContentLoggingEnabled;
                    });
                    options.SetVerbosityLevelAccessor(() => _configurationProvider.Monitoring.VerbosityLevel);
                });

                UseCcm(app);

                if (_configurationProvider.Monitoring.IsDevelopment)
                    UseSwagger(app);

                await PostInitializeAsync(app);

                _logger.Info("Application Initialized");
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed in {nameof(ConfigureAsync)} method", ex, callerClassName: nameof(Bootstrapper));
                throw;
            }
        }

        protected virtual async Task<ICcm> AddCcmAsync(IServiceCollection services) => await services.AddCcmAsync(_logger, new DefaultAzureCredential());

        protected virtual IConfigurationProvider AddConfigurationProvider(IServiceCollection services, ICcm ccm)
        {
            var configurationProvider = new ConfigurationProvider(ccm);

            services.AddSingleton<IConfigurationProvider>(configurationProvider);

            return configurationProvider;
        }

        protected virtual void RegisterMockableProviders(IServiceCollection services)
        {
            // TODO: Register your external API providers here
            // Example: services.AddRestProvider<IPaymentApiProvider, PaymentApiProvider>();
        }

        protected virtual void AddLoggerAppender(LoggerBuilder options) => options.AddConsoleAppender(true);

        protected virtual void AddSwagger(IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = _configurationProvider.Monitoring.ApplicationName,
                    Version = "v1",
                    Description = "TODO: Add your service description here."
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }

                options.AddSecurityDefinition("Authorization", new OpenApiSecurityScheme
                {
                    Description = "STS token for authentication. Example: \"{token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey
                });

                options.OperationFilter<AuthenticationOperationFilter>();

                options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            });
        }

        private sealed class AuthenticationOperationFilter : IOperationFilter
        {
            public void Apply(OpenApiOperation operation, OperationFilterContext context)
            {
                var hasAuthenticationAttribute = context.MethodInfo
                    .GetCustomAttributes(true)
                    .OfType<eToro.Infrastructure.Auth.Sts.Mvc.Attributes.AuthenticationAttribute>()
                    .Any();

                var classHasAuthenticationAttribute = context.MethodInfo.DeclaringType?
                    .GetCustomAttributes(true)
                    .OfType<eToro.Infrastructure.Auth.Sts.Mvc.Attributes.AuthenticationAttribute>()
                    .Any() ?? false;

                if (hasAuthenticationAttribute || classHasAuthenticationAttribute)
                {
                    operation.Security ??= new List<OpenApiSecurityRequirement>();
                    operation.Security.Add(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Authorization"
                                }
                            },
                            Array.Empty<string>()
                        }
                    });

                    operation.Responses.TryAdd("401", new OpenApiResponse
                    {
                        Description = "Unauthorized - Invalid or missing Authorization header"
                    });
                }
            }
        }

        protected virtual void UseCcm(IApplicationBuilder app) => app.UseCcm();

        protected virtual void UseSwagger(IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", _configurationProvider.Monitoring.ApplicationName);
                options.RoutePrefix = string.Empty;
            });
        }

        private void RegisterDependencies(IServiceCollection services)
        {
            RegisterServices(services);

            RegisterProviders(services);

            RegisterRepositories(services);

            RegisterJobs(services);
        }

        private static void RegisterServices(IServiceCollection services)
        {
            // TODO: Register your application services here
            // Example: services.AddSingleton<IOrderService, OrderService>();
        }

        private void RegisterProviders(IServiceCollection services)
        {
            RegisterMockableProviders(services);
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            // TODO: Register your data repositories here
            // Example: services.AddSingleton<IOrderRepository, OrderRepository>();
        }

        private static void RegisterJobs(IServiceCollection services)
        {
            // Register static cache loader jobs here
            // Example: services.AddStaticCacheLoaderJob<MetadataCacheLoaderJob, MetadataCache>();
        }

        private void RegisterApplicationLifetimeEvents(IHostApplicationLifetime hostApplicationLifetime)
        {
            if (hostApplicationLifetime == null)
                return;

            hostApplicationLifetime.ApplicationStarted.Register(() => _logger.Info("Application started"));

            hostApplicationLifetime.ApplicationStopping.Register(OnApplicationStopping);

            hostApplicationLifetime.ApplicationStopped.Register(() => _logger.Info("Application stopped"));
        }

        private void OnApplicationStopping()
        {
            _logger.Info("Application stopping");
        }

        protected virtual async Task PostInitializeAsync(IApplicationBuilder app)
        {
            // TODO: Uncomment if using static caching jobs
            // await app.ApplicationServices.UseStaticCacheLoaderJobsAsync();
            await Task.CompletedTask;
        }
    }
}
