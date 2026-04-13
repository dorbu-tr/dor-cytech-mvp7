using System.Net;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Exceptions;

namespace dor-ctyech-mvp7.Api.Exceptions
{
    /// <summary>
    /// EXAMPLE: Exception thrown when the X-Api-Key header is missing or invalid.
    /// Returns HTTP 401 Unauthorized.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// TODO: Keep this pattern when implementing API key-protected endpoints.
    /// </summary>
    public sealed class InvalidAdminSecretKeyException : MonitorHandledException
    {
        public InvalidAdminSecretKeyException()
            : base(HttpStatusCode.Unauthorized.ToString(), HttpStatusCode.Unauthorized,
                   HttpStatusCode.Unauthorized.ToString(), logLevel: Level.Warn)
        {
        }
    }
}
