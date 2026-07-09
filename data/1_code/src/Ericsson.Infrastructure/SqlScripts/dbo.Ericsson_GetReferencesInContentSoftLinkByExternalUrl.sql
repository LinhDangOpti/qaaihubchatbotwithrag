CREATE PROCEDURE Ericsson_GetReferencesInContentSoftLinkByExternalUrl
    @queryUrl NVARCHAR(500),
    @rootId INT = NULL

    AS
    BEGIN
        SET Nocount ON;

        IF @rootId IS NOT NULL
        BEGIN
            SELECT
                CSL.fkOwnerContentID AS ContentId,
                CSL.OwnerLanguageID AS LanguageBranchId,
                CSL.LinkURL AS Value,
                WC.PkId AS WorkContentId
            FROM dbo.tblContentSoftlink CSL
                     INNER JOIN dbo.tblWorkContent WC
                                ON WC.fkContentID = CSL.fkOwnerContentID
                                    AND WC.fkLanguageBranchID = CSL.OwnerLanguageID
                                    AND WC.Status = 4
                     INNER JOIN dbo.tblTree
                                ON tblTree.fkChildId = CSL.fkOwnerContentID
                                    AND tblTree.fkParentId = @rootId
            WHERE CSL.LinkURL LIKE @queryUrl + '%'
        END
        ELSE
        BEGIN
            SELECT
                CSL.fkOwnerContentID AS ContentId,
                CSL.OwnerLanguageID AS LanguageBranchId,
                CSL.LinkURL AS Value,
                WC.PkId AS WorkContentId
            FROM dbo.tblContentSoftlink CSL
                     INNER JOIN dbo.tblWorkContent WC
                                ON WC.fkContentID = CSL.fkOwnerContentID
                                    AND WC.fkLanguageBranchID = CSL.OwnerLanguageID
                                    AND WC.Status = 4
            WHERE CSL.LinkURL LIKE @queryUrl + '%'
        END
    END
