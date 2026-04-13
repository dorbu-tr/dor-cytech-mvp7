using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using eToro.Infrastructure.Monitoring.Abstract;
using eToro.Infrastructure.Monitoring.Concrete;
using eToro.Infrastructure.Monitoring.Enumerations;
using eToro.Infrastructure.Monitoring.Exceptions;
using dor-ctyech-mvp7.Infrastructure.Providers.Interfaces;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Parameters;
using dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Results;
using dor-ctyech-mvp7.Infrastructure.Repositories.Exceptions;
using dor-ctyech-mvp7.Infrastructure.Repositories.Interfaces;
using Microsoft.Data.SqlClient;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Concrete
{
    /// <summary>
    /// EXAMPLE: MSSQL repository using direct ADO.NET with stored procedures.
    /// Pattern: Parameters class input, Result class output, MonitorWrapper.
    /// TODO: Replace with your actual repository implementation.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public sealed class ExampleMssqlRepository : IExampleMssqlRepository
    {
        private readonly IConfigurationProvider _configurationProvider;
        private readonly IMonitorWrapper _monitorWrapper;

        public ExampleMssqlRepository(IConfigurationProvider configurationProvider, IMonitor monitor)
        {
            _configurationProvider = configurationProvider;
            _monitorWrapper = new MonitorWrapper(monitor, ComponentType.DatabaseRepository, nameof(ExampleMssqlRepository));
        }

        /// <inheritdoc />
        public async Task<GetExampleRecordByIdResult> GetByIdAsync(GetExampleRecordByIdParameters parameters, CancellationToken ct = default)
        {
            return await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                try
                {
                    await using var connection = new SqlConnection(_configurationProvider.ExampleMssqlDb.ConnectionString);
                    await OpenConnectionAsync(connection, ct);
                    await using var command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[GetExampleById]";
                    command.Parameters.AddWithValue("@Id", parameters.Id);
                    command.CommandTimeout = _configurationProvider.ExampleMssqlDb.TimeoutInSeconds;

                    await using var reader = await ExecuteReaderAsync(command, ct);

                    if (await reader.ReadAsync(ct))
                    {
                        var result = MapToResult(reader);
                        monitorData.Logs.Id = parameters.Id;
                        return result;
                    }

                    return null;
                }
                catch (Exception ex) when (ex is not MonitorException)
                {
                    throw new MonitorException("Error retrieving record", ex, new Dictionary<string, object>
                    {
                        ["Id"] = parameters.Id
                    });
                }
            }, new { parameters.Id });
        }

        /// <inheritdoc />
        public async Task<GetAllExampleRecordsResult> GetAllAsync(CancellationToken ct = default)
        {
            return await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                try
                {
                    await using var connection = new SqlConnection(_configurationProvider.ExampleMssqlDb.ConnectionString);
                    await OpenConnectionAsync(connection, ct);
                    await using var command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[GetAllExamples]";
                    command.CommandTimeout = _configurationProvider.ExampleMssqlDb.TimeoutInSeconds;

                    await using var reader = await ExecuteReaderAsync(command, ct);

                    var records = new List<GetExampleRecordByIdResult>();
                    while (await reader.ReadAsync(ct))
                    {
                        records.Add(MapToResult(reader));
                    }

                    monitorData.Logs.Count = records.Count;
                    return new GetAllExampleRecordsResult { Records = records };
                }
                catch (Exception ex) when (ex is not MonitorException)
                {
                    throw new MonitorException("Error retrieving all records", ex);
                }
            }, new { });
        }

        /// <inheritdoc />
        public async Task UpsertAsync(UpsertExampleRecordParameters parameters, CancellationToken ct = default)
        {
            await _monitorWrapper.ExecuteActionAsync(async monitorData =>
            {
                try
                {
                    await using var connection = new SqlConnection(_configurationProvider.ExampleMssqlDb.ConnectionString);
                    await OpenConnectionAsync(connection, ct);
                    await using var command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[UpsertExample]";
                    command.Parameters.AddWithValue("@Id", parameters.Id);
                    command.Parameters.AddWithValue("@Name", parameters.Name);
                    command.Parameters.AddWithValue("@Description", (object)parameters.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", parameters.IsActive);
                    command.CommandTimeout = _configurationProvider.ExampleMssqlDb.TimeoutInSeconds;

                    await ExecuteNonQueryAsync(command, ct);
                    monitorData.Logs.Id = parameters.Id;
                }
                catch (Exception ex) when (ex is not MonitorException)
                {
                    throw new MonitorException("Error upserting record", ex, new Dictionary<string, object>
                    {
                        ["Id"] = parameters.Id
                    });
                }
            }, new { parameters.Id, parameters.Name });
        }

        #region Helpers

        private async Task OpenConnectionAsync(DbConnection connection, CancellationToken ct)
        {
            try
            {
                await connection.OpenAsync(ct);
            }
            catch (Exception ex) when (ex is not MonitorException)
            {
                throw new SqlExceptionBase("Failed to open SQL connection", ex);
            }
        }

        private static async Task<SqlDataReader> ExecuteReaderAsync(SqlCommand command, CancellationToken ct)
        {
            try
            {
                return await command.ExecuteReaderAsync(ct);
            }
            catch (Exception ex)
            {
                throw GetSqlException(ex);
            }
        }

        private static async Task<int> ExecuteNonQueryAsync(SqlCommand command, CancellationToken ct)
        {
            try
            {
                return await command.ExecuteNonQueryAsync(ct);
            }
            catch (Exception ex)
            {
                throw GetSqlException(ex);
            }
        }

        private static SqlExceptionBase GetSqlException(Exception exception)
        {
            if (exception is SqlException { Number: -2 } or TimeoutException)
                return new SqlTimeoutException(exception);

            return new SqlExceptionBase("SQL execution error", exception);
        }

        private static GetExampleRecordByIdResult MapToResult(SqlDataReader reader)
        {
            return new GetExampleRecordByIdResult
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
            };
        }

        #endregion
    }
}
