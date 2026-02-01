using System.Linq;
using System.Threading.Tasks;
using NalabIPT102Domain.Models;
using IPT102Framework.Extensions;
using NalabIPT102Repository.Interfaces;

namespace IPT102Framework.Queries;

public class GetMedicineById
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storedProcedureName = "[dbo].[GetCourseById]";
    private readonly IRepository _repository;

    public GetMedicineById(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<MedicineModel?> ExecuteAsync(string id)
    {
        var parameters = id.ToDynamicParameters("Id");

        var result = await _repository.GetDataAsync<MedicineModel>(
            _connectionName,
            _storedProcedureName,
            parameters
        );

        return result.FirstOrDefault();
    }
}
