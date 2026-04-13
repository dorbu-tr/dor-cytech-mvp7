using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using eToro.Infrastructure.CentralConfigurationManager.Events;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Providers.Rest;
using eToro.Infrastructure.Providers.Rest.Entities;
using eToro.Infrastructure.Providers.Rest.Exceptions;
using Polly;
using Polly.CircuitBreaker;
using dor-ctyech-mvp7.Infrastructure.Providers.Exceptions;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Abstract
{
    /// <summary>
    /// Base class for REST providers with Polly circuit breaker support.
    /// All external API providers should inherit from this class.
    /// </summary>
    public abstract class PolicyRestProviderBase : RestProviderBase
    {
        protected readonly IConfigurationProvider ConfigurationProvider;

        private readonly string _apiName;

        private AsyncPolicy _asyncPolicy;

        private int _circuitBreakerMaxErrorsAllowedInARow;

        private int _circuitBreakerDurationOfBreakInMs;

        private readonly Stopwatch _circuitBreakerRetryAfterStopwatch = new();

        private const string SunsetHeaderName = "Sunset";

        protected PolicyRestProviderBase(
            IMonitor monitor,
            IConfigurationProvider configurationProvider,
            string apiName,
            int circuitBreakerMaxErrorsAllowedInARow,
            int circuitBreakerDurationOfBreakInMs) : base(monitor)
        {
            ConfigurationProvider = configurationProvider;

            _apiName = apiName;

            InitCircuitBreaker(circuitBreakerMaxErrorsAllowedInARow, circuitBreakerDurationOfBreakInMs);

            ConfigurationProvider.KeyChangedEvent += (_, args) =>
            {
                if (args.ChangedItems.Any(x =>
                        x.Key.Equals(CircuitBreakerMaxErrorsAllowedInARowCcmKey, StringComparison.OrdinalIgnoreCase) ||
                        x.Key.Equals(CircuitBreakerDurationOfBreakInMsCcmKey, StringComparison.OrdinalIgnoreCase)))
                {
                    if (TryExtractCcmValue(args, CircuitBreakerMaxErrorsAllowedInARowCcmKey, out var newCircuitBreakerMaxErrorsAllowedInARow) &&
                        TryExtractCcmValue(args, CircuitBreakerDurationOfBreakInMsCcmKey, out var newCircuitBreakerDurationOfBreakInMs))
                    {
                        InitCircuitBreaker(newCircuitBreakerMaxErrorsAllowedInARow, newCircuitBreakerDurationOfBreakInMs);
                    }
                }
            };
        }

        protected abstract string CircuitBreakerMaxErrorsAllowedInARowCcmKey { get; }

        protected abstract string CircuitBreakerDurationOfBreakInMsCcmKey { get; }

        protected async Task<RestResponse<TSuccess>> SendRequestGetResponseWithPolicyAsync<TSuccess>(RestRequest request) where TSuccess : class
        {
            try
            {
                var response = !ConfigurationProvider.Feature.UseCircuitBreakerPolicy
                    ? await SendRequestGetResponseAsync<TSuccess>(request)
                    : await _asyncPolicy.ExecuteAsync(async () => await SendRequestGetResponseAsync<TSuccess>(request));

                if (response.Headers.TryGetValues(SunsetHeaderName, out var sunsetValues))
                {
                    var sunsetValue = sunsetValues.FirstOrDefault();
                    MonitorWrapper.Logger.Warn("API deprecation warning: Sunset header detected", additionalData: new
                    {
                        ApiName = _apiName,
                        SunsetDate = sunsetValue,
                        Request = request.LogAdditionalData
                    });
                }

                return response;
            }
            catch (BrokenCircuitException ex)
            {
                MonitorWrapper.Logger.Warn("Circuit is broken", ex, new { ApiName = _apiName, CircuitBreakerDurationOfBreakInMs = _circuitBreakerDurationOfBreakInMs, CircuitBreakerMaxErrorsAllowedInARow = _circuitBreakerMaxErrorsAllowedInARow });

                var retryAfterInSeconds = (int)TimeSpan.FromMilliseconds(_circuitBreakerDurationOfBreakInMs - _circuitBreakerRetryAfterStopwatch.Elapsed.TotalMilliseconds).TotalSeconds;

                throw new TooManyRequestsException(_apiName, ex, retryAfterInSeconds);
            }
            catch (Exception ex)
            {
                if (ex is RestProviderRequestException { StatusCode: HttpStatusCode.TooManyRequests } restProviderRequestException)
                {
                    var retryAfterInSeconds = 0;
                    var retryAfterHeader = restProviderRequestException.Headers.RetryAfter;
                    if (retryAfterHeader is { Delta: not null })
                        retryAfterInSeconds = (int)retryAfterHeader.Delta.Value.TotalSeconds;

                    throw new TooManyRequestsException(_apiName, ex, retryAfterInSeconds);
                }

                throw new ApiDependencyException(_apiName, ex);
            }
        }

        private void InitCircuitBreaker(int circuitBreakerMaxErrorsAllowedInARow, int circuitBreakerDurationOfBreakInMs)
        {
            MonitorWrapper.Logger.Info("Initializing circuit breaker", new { ApiName = _apiName, CircuitBreakerMaxErrorsAllowedInARow = circuitBreakerMaxErrorsAllowedInARow, CircuitBreakerDurationOfBreakInMs = circuitBreakerDurationOfBreakInMs });

            _asyncPolicy = Policy
                .Handle<Exception>(ex => ex is RestProviderRequestException restProviderRequestException &&
                                              ((int)restProviderRequestException.StatusCode >= (int)HttpStatusCode.InternalServerError ||
                                               restProviderRequestException.StatusCode == 0))
                .CircuitBreakerAsync(circuitBreakerMaxErrorsAllowedInARow,
                    TimeSpan.FromMilliseconds(circuitBreakerDurationOfBreakInMs),
                    onBreak: (ex, breakDelay) =>
                    {
                        _circuitBreakerRetryAfterStopwatch.Restart();
                        MonitorWrapper.Logger.Warn("Circuit onBreak event", ex, new { ApiName = _apiName, BreakDelayInSeconds = breakDelay.TotalSeconds });
                    },
                    onReset: () =>
                    {
                        _circuitBreakerRetryAfterStopwatch.Reset();
                        MonitorWrapper.Logger.Info("Circuit onReset event", new { ApiName = _apiName });
                    });

            _circuitBreakerMaxErrorsAllowedInARow = circuitBreakerMaxErrorsAllowedInARow;
            _circuitBreakerDurationOfBreakInMs = circuitBreakerDurationOfBreakInMs;

            MonitorWrapper.Logger.Info("Circuit breakers initialized", new { ApiName = _apiName, CircuitBreakerMaxErrorsAllowedInARow = circuitBreakerMaxErrorsAllowedInARow, CircuitBreakerDurationOfBreakInMs = circuitBreakerDurationOfBreakInMs });
        }

        private bool TryExtractCcmValue(KeyChangedEventArgs args, string ccmKey, out int newCcmValue)
        {
            var ccmValue = args.ChangedItems.First(k => k.Key.Equals(ccmKey)).NewValue.Value;
            if (!int.TryParse(ccmValue, out newCcmValue))
            {
                MonitorWrapper.Logger.Warn("Failed to parse new value to reinitialize circuit breaker on KeyChangedEvent", additionalData: new Dictionary<string, object>
                {
                    ["CcmKey"] = ccmKey,
                    ["CcmInvalidValue"] = ccmValue
                });

                return false;
            }

            return true;
        }
    }
}
