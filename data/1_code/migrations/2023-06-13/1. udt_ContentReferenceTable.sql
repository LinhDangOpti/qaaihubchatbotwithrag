/* Create a table type. */
CREATE TYPE eri.udt_ContentReferenceTable
AS TABLE
(
	ContentId int NOT NULL,
	ContentLanguage varchar(5) NOT NULL
);
GO

 UPDATE eri.DatabaseVersion SET [Version] = 3
 GO