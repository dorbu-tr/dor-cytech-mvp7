using System.Collections.Generic;
using System.Net;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Exceptions;

namespace dor-ctyech-mvp7.Application.Exceptions
{
    /// <summary>
    /// Exception thrown for bad request scenarios.
    /// Returns HTTP 400 Bad Request.
    /// </summary>
    public sealed class BadRequestException : MonitorHandledException
    {
        public BadRequestException(string message, string errorCode, IDictionary<string, object> data = null)
            : base(message, HttpStatusCode.BadRequest, errorCode, data, Level.Warn)
        {
        }
    }
}
