CREATE TABLE eri.DatabaseVersion
(
	Version int NOT NULL PRIMARY KEY
)
GO

IF NOT EXISTS(SELECT 1 FROM eri.DatabaseVersion)
BEGIN
	INSERT INTO eri.DatabaseVersion (Version) Values(0)
END
GO