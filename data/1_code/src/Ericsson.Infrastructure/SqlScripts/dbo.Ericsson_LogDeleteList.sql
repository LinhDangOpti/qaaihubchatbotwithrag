CREATE PROCEDURE Ericsson_LogDeleteList
    @Ids NVARCHAR(MAX)
AS
BEGIN
    DELETE FROM eri.EricssonLogs
    WHERE Id IN (SELECT value FROM STRING_SPLIT(@Ids, ','))
END