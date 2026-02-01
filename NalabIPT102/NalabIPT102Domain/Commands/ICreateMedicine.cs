using NalabIPT102Domain.Models;

namespace NalabIPT102Domain.Commands;

public interface ICreateMedicine
{
    Task<bool> ExecuteAsync(MedicineModel model);
}
