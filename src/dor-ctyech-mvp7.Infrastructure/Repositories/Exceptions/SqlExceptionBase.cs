using System;
using System.Collections.Generic;
using eToro.Infrastructure.Monitoring.Exceptions;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Exceptions
{
    /// <summary>
    /// EXAMPLE: Base exception for SQL database errors. Inherits MonitorException.
    /// TODO: Rename namespace for your actual project.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public class SqlExceptionBase(string message, Exception innerException, IDictionary<string, object> data = null)
        : MonitorException(message, innerException, data);
}
