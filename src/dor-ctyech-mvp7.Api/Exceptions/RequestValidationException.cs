using System.Net;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Exceptions;
using dor-ctyech-mvp7.Api.Enumerations;

namespace dor-ctyech-mvp7.Api.Exceptions
{
    /// <summary>
    /// Exception thrown when request validation fails.
    /// Returns HTTP 400 Bad Request.
    /// </summary>
    public sealed class RequestValidationException : MonitorHandledException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequestValidationException"/> class.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="errorCode">The error code.</param>
        public RequestValidationException(string message, ErrorCode errorCode)
            : base(message, HttpStatusCode.BadRequest, errorCode.ToString(), logLevel: Level.Warn)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestValidationException"/> class.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="errorCode">The error code as string.</param>
        public RequestValidationException(string message, string errorCode)
            : base(message, HttpStatusCode.BadRequest, errorCode, logLevel: Level.Warn)
        {
        }
    }
}
