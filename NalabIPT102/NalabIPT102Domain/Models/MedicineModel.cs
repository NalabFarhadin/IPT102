using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NalabIPT102Domain.Models;

public class MedicineModel
{
    public string? MedicineId { get; set; }
    public string? MedicineCode { get; set; }
    public string? MedicineTitle { get; set; }
    public double MedicineCredit { get; set; }
}
