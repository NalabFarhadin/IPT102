using Dapper;
using IPT102Framework.Extensions;
using NalabIPT102Domain.Models;
using NalabIPT102Domain.Queries;
using NalabIPT102Repository.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace NalabIPT102Framework.Queries;

public class GetMedicineByCode : IGetMedicineByCode
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storeProcedureName = "[dbo].[GetCourseByCode]";
    private readonly IRepository _repository;

    public GetMedicineByCode(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<MedicineModel?> ExecuteAsync(string code)
    {
        var parameters = code.ToDynamicParameters("Code");

        var data = await _repository.GetDataAsync<MedicineModel>(
            _connectionName,
            _storeProcedureName,
            parameters
        );

        return data.FirstOrDefault();
    }
}
