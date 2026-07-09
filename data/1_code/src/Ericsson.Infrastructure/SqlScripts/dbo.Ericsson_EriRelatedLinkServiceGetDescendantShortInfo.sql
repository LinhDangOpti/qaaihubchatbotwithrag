CREATE PROCEDURE Ericsson_EriRelatedLinkServiceGetDescendantShortInfo
    @ContentTreeStructure NVARCHAR(MAX),
    @ContentTypeIds NVARCHAR(MAX)
AS
BEGIN
    SELECT pkId,
           ContentGUID,
           fkContentTypeId AS ContentTypeId
    FROM tblContent
    WHERE 1 = 1
      AND (@ContentTreeStructure IS NULL OR tblContent.ContentPath LIKE '.' + @ContentTreeStructure + '.%')
      AND (@ContentTypeIds IS NULL OR
           tblContent.fkContentTypeId IN (SELECT value FROM STRING_SPLIT(@ContentTypeIds, ',')))
END