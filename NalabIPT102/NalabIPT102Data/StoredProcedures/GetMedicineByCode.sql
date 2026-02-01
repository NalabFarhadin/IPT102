CREATE PROCEDURE [dbo].[GetMedicineByCode]
	@Code NVARCHAR(24) = NULL
AS
BEGIN
	-- checks

	SELECT a.[Id] AS MedicineId,
		a.[Code] AS MedicineCode,
		a.[Title] AS MedicineTitle,
		a.[Credit] AS MedicineCredit
	FROM [dbo].[Medicine] AS a
	WHERE a.[Code] = @Code
END