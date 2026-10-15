using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Connect.Infrastructure.Data
{
    public sealed class DapperContext
    {
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is not configured.");
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(
            string procedureName,
            object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            return await connection.QueryAsync<T>(command);
        }

        public async Task<T?> ExecuteStoredProcedureSingleAsync<T>(
            string procedureName,
            object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<T>(command);
        }

        public async Task<int> ExecuteStoredProcedureNonQueryAsync(
            string procedureName,
            object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }
    }
}
