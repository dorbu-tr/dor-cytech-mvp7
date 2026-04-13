using System;
using System.Net;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Exceptions;

namespace dor-ctyech-mvp7.Application.Exceptions
{
    /// <summary>
    /// Exception thrown for conflict scenarios (e.g., duplicate resource).
    /// Returns HTTP 409 Conflict.
    /// </summary>
    public sealed class ConflictHandledException : MonitorHandledException
    {
        public ConflictHandledException(string message, string errorCode, Exception innerException = null)
            : base(message, HttpStatusCode.Conflict, errorCode, logLevel: Level.Warn, innerException: innerException)
        {
        }
    }
}
