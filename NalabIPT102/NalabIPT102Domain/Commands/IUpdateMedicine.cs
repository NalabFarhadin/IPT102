using NalabIPT102Domain.Models;

namespace NalabIPT102Domain.Commands;

public interface IUpdateMedicine
{
    Task<bool> ExecuteAsync(MedicineModel model);
}
