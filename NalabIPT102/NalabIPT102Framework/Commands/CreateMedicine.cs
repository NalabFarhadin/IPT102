using NalabIPT102Domain.Commands;
using NalabIPT102Domain.Models;         
using NalabIPT102Framework.Extensions;
using NalabIPT102Repository;
using NalabIPT102Repository.Interfaces;
using System.Threading.Tasks;

namespace NalabIPT102Framework.Commands;

public class CreateMedicine : ICreateMedicine
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storedProcedureName = "[dbo].[CreateMedicine]";
    private readonly IRepository _repository;

    public CreateMedicine(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> ExecuteAsync(MedicineModel model)
    {
        var p = model.ToSupplierDynamicParameters();
        return await _repository.SaveDataAsync(_connectionName, _storedProcedureName, p);
    }
}
