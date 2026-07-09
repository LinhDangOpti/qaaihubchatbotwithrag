CREATE PROCEDURE Ericsson_EriRelatedLinkServiceGetReferencesToContentInSoftLink
    @RootPath NVARCHAR(255) = NULL,
    @ContentTypeIds NVARCHAR(MAX) = NULL
AS
BEGIN
    DECLARE @pages AS editDeletePageInternalTable;

    INSERT INTO @pages (pkID, PageGUID)
    SELECT pkid, ContentGUID as PageGUID
    FROM tblContent
    WHERE 1 = 1
      AND (@RootPath IS NULL OR tblContent.ContentPath LIKE @RootPath + '%')
      AND (
        @ContentTypeIds IS NULL
            OR tblContent.fkContentTypeId IN (SELECT value FROM STRING_SPLIT(@ContentTypeIds, ','))
        );

    EXEC eri.relatedLinks @pages;
END