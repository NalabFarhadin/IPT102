CREATE PROCEDURE [dbo].[DeleteMedicine]
	@Id NVARCHAR(40) = NULL
AS
BEGIN
	
	IF LEN(LTRIM(RTRIM(COALESCE(@Id, N'')))) = 0 RETURN;

	DELETE FROM [dbo].[Medicine]
	WHERE [Id] = @Id;
END