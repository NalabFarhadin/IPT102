using System.Data;
using Dapper;
using NalabIPT102Domain.Models;   

namespace NalabIPT102Framework.Extensions;

public static class MedicineExtension
{
	public static DynamicParameters ToSupplierDynamicParameters(this MedicineModel model)
	{
		var p = new DynamicParameters();

		p.Add("@Id", model.MedicineId, DbType.String, ParameterDirection.Input);
		p.Add("@Code", model.MedicineCode, DbType.String, ParameterDirection.Input);
		p.Add("@Title", model.MedicineTitle, DbType.String, ParameterDirection.Input);
		p.Add("@Credit", model.MedicineCredit, DbType.Double, ParameterDirection.Input);

		return p;
	}
}
