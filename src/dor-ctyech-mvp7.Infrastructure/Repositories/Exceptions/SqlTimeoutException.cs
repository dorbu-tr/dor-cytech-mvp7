using System;
using System.Collections.Generic;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Exceptions
{
    /// <summary>
    /// EXAMPLE: Thrown when a SQL command times out.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class SqlTimeoutException(Exception innerException, IDictionary<string, object> data = null)
        : SqlExceptionBase("Got timeout exception", innerException, data);
}
