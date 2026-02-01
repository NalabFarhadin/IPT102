using NalabIPT102Domain.Models;

namespace NalabIPT102Domain.Queries;

public interface IGetMedicineByCode
{
    Task<MedicineModel?> ExecuteAsync(string code);
}
