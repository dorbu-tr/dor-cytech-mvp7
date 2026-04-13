using System;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Exceptions
{
    /// <summary>
    /// Exception thrown when an external API dependency fails.
    /// This will be caught in the Application layer and converted to a HandledException.
    /// </summary>
    public sealed class ApiDependencyException : Exception
    {
        public string ApiName { get; }

        public ApiDependencyException(string apiName, Exception innerException)
            : base($"External API dependency failed: {apiName}", innerException)
        {
            ApiName = apiName;
        }
    }
}
