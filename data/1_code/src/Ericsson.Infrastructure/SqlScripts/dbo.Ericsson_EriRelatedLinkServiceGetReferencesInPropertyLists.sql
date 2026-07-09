CREATE PROCEDURE Ericsson_EriRelatedLinkServiceGetReferencesInPropertyLists
    @ContentId INT,
    @PropertyDefinitionIds NVARCHAR(MAX)
AS
BEGIN
    SELECT LongString
    FROM [dbo].[tblWorkContentProperty]
             INNER JOIN tblWorkContent
                        ON tblWorkContent.pkID = tblWorkContentProperty.fkWorkContentID
    WHERE tblWorkContent.fkContentID = @ContentId
      AND tblWorkContent.Status = 4
      AND fkPropertyDefinitionID IN (SELECT value FROM STRING_SPLIT(@PropertyDefinitionIds, ','))
END