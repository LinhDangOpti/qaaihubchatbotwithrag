-- drop table eri.PrioritizedLandingPage
CREATE TABLE eri.PrioritizedLandingPage
(
	ContentId int NOT NULL,
	ContentLanguage varchar(5) NOT NULL,
	IsBoosted bit NOT NULL DEFAULT 0,
	IsOutdated bit NOT NULL DEFAULT 0

	CONSTRAINT PK_PrioritizedLandingPage PRIMARY KEY(ContentId, ContentLanguage)
)
GO

/* Create a table type. */
CREATE TYPE eri.ContentReferenceTableType
AS TABLE
(
	ContentId int NOT NULL,
	ContentLanguage varchar(5) NOT NULL
);
GO

 UPDATE eri.DatabaseVersion SET [Version] = 2
 GO
