using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NalabIPT102Repository.Interfaces;

namespace NalabIPT102Repository;

public class Repository : IRepository
{
    private readonly IConfiguration _configuration;

    public Repository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<IEnumerable<T>> GetDataAsync<T>(
        string connectionName,
        string storedProcedure,
        DynamicParameters parameters)
    {
        var connectionString = _configuration.GetConnectionString(connectionName);

        using var connection = new SqlConnection(connectionString);

        return await connection.QueryAsync<T>(
            storedProcedure,
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<bool> SaveDataAsync(
        string connectionName,
        string storedProcName,
        DynamicParameters parameters = null)
    {
        var connectionString = _configuration.GetConnectionString(connectionName);
        using var connection = new SqlConnection(connectionString);

        var rows = parameters is null
            ? await connection.ExecuteAsync(storedProcName, commandType: CommandType.StoredProcedure)
            : await connection.ExecuteAsync(storedProcName, parameters, commandType: CommandType.StoredProcedure);

        return rows > 0;
    }
}
