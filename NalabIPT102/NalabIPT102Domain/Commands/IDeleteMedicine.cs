using NalabIPT102Domain.Models;

namespace NalabIPT102Domain.Commands;

public interface IDeleteMedicine
{
    Task<bool> ExecuteAsync(MedicineModel model);
}
