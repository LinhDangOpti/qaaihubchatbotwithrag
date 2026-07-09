CREATE PROCEDURE Ericsson_GetReferencesInContentPropertyByExternalUrl
    @queryUrl NVARCHAR(500),
    @rootId INT = NULL,
    @PropertyTypeList eri.udt_ContentReferenceTable READONLY

    AS
BEGIN
    SET NOCOUNT ON;

    IF @rootId IS NOT NULL
        BEGIN
            SELECT
                CP.fkContentID AS ContentId,
                CP.fkLanguageBranchID AS LanguageBranchId,
                CP.LongString AS Value,
                WC.PkId AS WorkContentId
            FROM dbo.tblContentProperty CP
                     INNER JOIN dbo.tblPropertyDefinition PD
                                ON PD.pkID = CP.fkPropertyDefinitionID
                     INNER JOIN dbo.tblWorkContent WC
                                ON WC.fkContentID = CP.fkContentID
                                    AND WC.fkLanguageBranchID = CP.fkLanguageBranchID
                                    AND WC.Status = 4
                     INNER JOIN dbo.tblTree
                                ON tblTree.fkChildId = CP.fkContentID
                                    AND tblTree.fkParentId = @rootId
            WHERE
                PD.fkPropertyDefinitionTypeID IN (SELECT ContentId FROM @PropertyTypeList)
              AND CP.LongString LIKE '%' + @queryUrl + '%'
        END
    ELSE
        BEGIN
            SELECT
                CP.fkContentID AS ContentId,
                CP.fkLanguageBranchID AS LanguageBranchId,
                CP.LongString AS Value,
                WC.PkId AS WorkContentId
            FROM dbo.tblContentProperty CP
                     INNER JOIN dbo.tblPropertyDefinition PD
                                ON PD.pkID = CP.fkPropertyDefinitionID
                     INNER JOIN dbo.tblWorkContent WC
                                ON WC.fkContentID = CP.fkContentID
                                    AND WC.fkLanguageBranchID = CP.fkLanguageBranchID
                                    AND WC.Status = 4
            WHERE
                PD.fkPropertyDefinitionTypeID IN (SELECT ContentId FROM @PropertyTypeList)
              AND CP.LongString LIKE '%' + @queryUrl + '%'
        END
END
