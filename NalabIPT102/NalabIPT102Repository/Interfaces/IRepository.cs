using System;
using NalabIPT102Repository.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace NalabIPT102Repository.Interfaces;

public interface IRepository
{
    Task<IEnumerable<T>> GetDataAsync<T>(
        string connectionName,
        string storedProcedure,
        DynamicParameters parameters
    );

    Task<bool> SaveDataAsync(
        string connectionName,
        string storedProcName,
        DynamicParameters parameters = null
    );
}
