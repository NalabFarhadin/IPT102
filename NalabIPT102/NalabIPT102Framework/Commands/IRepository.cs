using Dapper;

namespace NalabIPT102Framework.Commands
{
    public interface IRepository
    {
        Task GetAllAsync<T>(string storeProcedureName, DynamicParameters parameters);
        Task GetDataAsync<T>(string connectionName, string storeProcedureName, DynamicParameters parameters);
        Task<bool> SaveDataAsync(string connectionName, string storedProcedureName, DynamicParameters p);
    }
}