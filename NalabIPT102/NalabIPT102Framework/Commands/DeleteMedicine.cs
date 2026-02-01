using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NalabIPT102Domain.Commands;
using NalabIPT102Domain.Models;
using NalabIPT102Framework.Extensions;
using NalabIPT102Repository.Interfaces;

namespace NalabIPT102Framework.Commands;

public class DeleteMedicine : IDeleteMedicine
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storedProcedureName;
    private readonly IRepository _repository;

    public DeleteMedicine(IRepository reposository)
    {
        _storedProcedureName = "[dbo].[DeleteMedicine]";
        _repository = _repository;
    }

    public async Task<bool> ExecuteAsync(MedicineModel model)
    {
        var p = model.ToSupplierDynamicParameters();
        return await _repository.SaveDataAsync(_connectionName, _storedProcedureName, p);
    }
}
