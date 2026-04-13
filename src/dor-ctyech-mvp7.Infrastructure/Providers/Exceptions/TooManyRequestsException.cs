using System;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Exceptions
{
    /// <summary>
    /// Exception thrown when circuit breaker is open or rate limit exceeded.
    /// This will be caught in the Application layer and converted to a HandledException.
    /// </summary>
    public sealed class TooManyRequestsException : Exception
    {
        public string ApiName { get; }
        public int RetryAfterInSeconds { get; }

        public TooManyRequestsException(string apiName, Exception innerException, int retryAfterInSeconds)
            : base($"Too many requests to {apiName}. Retry after {retryAfterInSeconds} seconds.", innerException)
        {
            ApiName = apiName;
            RetryAfterInSeconds = retryAfterInSeconds;
        }
    }
}
