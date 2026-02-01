CREATE TABLE [dbo].[Medicine]
(
	[Id] NVARCHAR(40) NOT NULL,
	[Code] NVARCHAR(24),
	[Title] NVARCHAR(128),
	[Credit] NUMERIC(5, 2),

	CONSTRAINT PK_Medicine_ID PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE NONCLUSTERED INDEX [IX_Medicine_Code] ON [dbo].[Medicine] ([Code] ASC)
WHERE [Code] IS NOT NULL;
