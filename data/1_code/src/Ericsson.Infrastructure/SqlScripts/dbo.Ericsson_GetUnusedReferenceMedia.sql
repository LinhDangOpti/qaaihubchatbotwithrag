CREATE PROCEDURE [dbo].[Ericsson_GetUnusedReferenceMedia]
	@MediaTypes NVARCHAR(100),
	@GlobalBlockFolderID INT,
	@SearchQuery NVARCHAR(50),
	@PageNumber INT,
    @PageSize INT,
	@TotalRecords INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	-- Calculate total records
	SELECT @TotalRecords = COUNT(*)
	FROM tblContent C 
	JOIN tblContentLanguage CL ON CL.fkContentID = C.pkID
    WHERE C.fkContentTypeID IN (SELECT value FROM STRING_SPLIT(@MediaTypes, ','))
    AND C.ContentPath LIKE '.1.' + CAST(@GlobalBlockFolderID AS NVARCHAR) + '%'
	AND (@SearchQuery IS NULL OR CL.Name LIKE '%' + @SearchQuery + '%')
    AND NOT EXISTS (
        SELECT 1
        FROM tblContentProperty 
        INNER JOIN tblContent ON tblContentProperty.fkContentID = tblContent.pkID
        WHERE tblContentProperty.ContentLink = C.pkID AND tblContent.Deleted = 0
    )
    AND NOT EXISTS (
        SELECT 1 
        FROM tblContentSoftlink 
        INNER JOIN tblContent ON tblContentSoftlink.fkOwnerContentID = tblContent.pkID
        WHERE tblContentSoftlink.fkReferencedContentGUID = C.ContentGUID AND tblContent.Deleted = 0
    )

	-- Select paginated results
    SELECT C.pkID, CL.Name
    FROM tblContent C 
	JOIN tblContentLanguage CL ON CL.fkContentID = C.pkID
    WHERE C.fkContentTypeID IN (SELECT value FROM STRING_SPLIT(@MediaTypes, ','))
    AND C.ContentPath LIKE '.1.' + CAST(@GlobalBlockFolderID AS NVARCHAR) + '%'
	AND (@SearchQuery IS NULL OR CL.Name LIKE '%' + @SearchQuery + '%')
    AND NOT EXISTS (
        SELECT 1
        FROM tblContentProperty 
        INNER JOIN tblContent ON tblContentProperty.fkContentID = tblContent.pkID
        WHERE tblContentProperty.ContentLink = C.pkID AND tblContent.Deleted = 0
    )
    AND NOT EXISTS (
        SELECT 1 
        FROM tblContentSoftlink 
        INNER JOIN tblContent ON tblContentSoftlink.fkOwnerContentID = tblContent.pkID
        WHERE tblContentSoftlink.fkReferencedContentGUID = C.ContentGUID AND tblContent.Deleted = 0
    )
	ORDER BY C.pkID
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END