CREATE PROCEDURE Ericsson_EriRelatedLinkServiceGetRelatedContentsInPropertyLists
    @ContentTreeStructure NVARCHAR(MAX) = NULL,
    @ContentTypesIds NVARCHAR(MAX) = NULL,
    @PropertyDefinitionIds NVARCHAR(MAX)
AS
BEGIN
    IF @ContentTreeStructure IS NOT NULL AND @ContentTypesIds IS NOT NULL
        BEGIN
            SELECT LongString,
                   tblWorkContent.fkContentID                    as ContentId,
                   tblWorkContent.pkID                           as WorkId,
                   tblWorkContentProperty.fkPropertyDefinitionID as PropertyDefinitionID
            FROM [dbo].[tblWorkContentProperty]
                     INNER JOIN tblWorkContent
                                ON tblWorkContent.pkID = tblWorkContentProperty.fkWorkContentID
                     INNER JOIN (
                                     SELECT pkID, fkContentTypeID, ContentGUID
                                     FROM tblContent
                                     WHERE 1 = 1
                                       AND (
                                                @ContentTreeStructure IS NULL
                                                OR
                                                tblContent.ContentPath LIKE '.' + @ContentTreeStructure + '.%'
                                           )
                                       AND (
                                                @ContentTypesIds IS NULL
                                                OR
                                                tblContent.fkContentTypeId IN
                                                    (
                                                        SELECT value
                                                        FROM STRING_SPLIT(@ContentTypesIds, ',')
                                                    )
                                           )
                                 ) tblContent
                                ON tblContent.pkID = tblWorkContent.fkContentID
            WHERE tblWorkContent.Status = 4
              AND fkPropertyDefinitionID IN (SELECT value FROM STRING_SPLIT(@PropertyDefinitionIds, ','))
        END
    ELSE
        SELECT LongString,
               tblWorkContent.fkContentID                    as ContentId,
               tblWorkContent.pkID                           as WorkId,
               tblWorkContentProperty.fkPropertyDefinitionID as PropertyDefinitionID
        FROM [dbo].[tblWorkContentProperty]
                 INNER JOIN tblWorkContent
                            ON tblWorkContent.pkID = tblWorkContentProperty.fkWorkContentID
        WHERE tblWorkContent.Status = 4
          AND fkPropertyDefinitionID IN (SELECT value FROM STRING_SPLIT(@PropertyDefinitionIds, ','))
END
go

