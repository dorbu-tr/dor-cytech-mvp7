using System.Collections.Generic;
using System.Net;
using eToro.Infrastructure.Logging.Enumerations;
using eToro.Infrastructure.Monitoring.Exceptions;

namespace dor-ctyech-mvp7.Application.Exceptions
{
    /// <summary>
    /// Exception thrown when a resource is not found.
    /// Returns HTTP 404 Not Found.
    /// TODO: Rename to match your resource (e.g., OrderNotFoundException).
    /// </summary>
    public sealed class ResourceNotFoundException : MonitorHandledException
    {
        public ResourceNotFoundException(IDictionary<string, object> data = null)
            : base("Resource not found", HttpStatusCode.NotFound, "ResourceNotFound", data, Level.Warn)
        {
        }
    }
}
