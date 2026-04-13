using System;
using System.Net;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Exceptions;

namespace dor-ctyech-mvp7.Application.Exceptions
{
    /// <summary>
    /// Exception thrown when user does not have permission.
    /// Returns HTTP 403 Forbidden.
    /// </summary>
    public sealed class ForbiddenHandledException : MonitorHandledException
    {
        public ForbiddenHandledException(string message, string errorCode, Exception innerException = null)
            : base(message, HttpStatusCode.Forbidden, errorCode, logLevel: Level.Warn, innerException: innerException)
        {
        }
    }
}
