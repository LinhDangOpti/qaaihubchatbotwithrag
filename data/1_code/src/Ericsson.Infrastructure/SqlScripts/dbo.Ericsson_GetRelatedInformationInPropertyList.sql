CREATE PROCEDURE [dbo].[Ericsson_GetRelatedInformationInPropertyList]
    @PropertyDefinitionIds VARCHAR(MAX),
    @ContentPropertyId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @GuidWithoutHyphen VARCHAR(32) = REPLACE(CAST(@ContentPropertyId AS VARCHAR(36)), '-', '');
    DECLARE @GuidWithHyphen VARCHAR(36) = CAST(@ContentPropertyId AS VARCHAR(36));

    -- Create temp table for property definition IDs
    CREATE TABLE #PropertyDefinitionIds
    (
        Id int
    );

    -- Split and insert property definition IDs
    INSERT INTO #PropertyDefinitionIds (Id)
    SELECT value FROM STRING_SPLIT(@PropertyDefinitionIds, ',');

    -- Main query
    SELECT
        CP.fkContentID,
        CP.fkLanguageBranchID,
        CL.name
    FROM tblContentProperty CP
             INNER JOIN tblContentLanguage CL
                        ON CP.fkContentID = CL.fkContentID AND CP.fkLanguageBranchID = CL.fkLanguageBranchID
             INNER JOIN tblContent C
                        ON C.pkID = CP.fkContentID
    WHERE C.Deleted = 0
        AND CP.fkPropertyDefinitionID IN (SELECT Id FROM #PropertyDefinitionIds)
        AND (
        CP.LongString LIKE '%' + @GuidWithoutHyphen + '%'
            OR CP.LongString LIKE '%' + @GuidWithHyphen + '%'
        );

    -- Cleanup
    DROP TABLE #PropertyDefinitionIds;
END