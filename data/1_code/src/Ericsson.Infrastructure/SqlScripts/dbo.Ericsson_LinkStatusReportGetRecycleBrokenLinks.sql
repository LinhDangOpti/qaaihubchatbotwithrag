CREATE PROCEDURE [dbo].[Ericsson_LinkStatusReportGetRecycleBrokenLinks]
    @SkipCount INT,
    @MaxResults INT,
	@ExcludePropertyIds NVARCHAR(MAX) = NULL,
	@TotalCount INT OUTPUT
AS
BEGIN
WITH DeleteItems AS
         (
             SELECT LOWER('~/link/' + REPLACE(ContentGUID, '-', '') + '.aspx') AS deleteUrl
             FROM tblContent
                      INNER JOIN tblTree ON tblContent.pkID = tblTree.fkChildID
             WHERE tblTree.fkParentID = 2
         )
SELECT *
INTO #TempResults
FROM tblContentSoftlink
         INNER JOIN tblTree ON fkOwnerContentID = tblTree.fkChildID
WHERE
    tblTree.fkParentID = 5
  AND (
    @ExcludePropertyIds IS NULL
        OR
    @ExcludePropertyIds = ''
        OR
        [fkOwnerPropertyDefinitionID] NOT IN (SELECT value FROM STRING_SPLIT(@ExcludePropertyIds, ','))
        OR
        [fkOwnerPropertyDefinitionID] IS NULL
    )
  AND (EXISTS
    (SELECT 1
     FROM DeleteItems
     WHERE LinkURL = deleteUrl));


-- Set the output parameter
SELECT @TotalCount = COUNT(*) FROM #TempResults;

-- Return the paginated results
SELECT *
FROM #TempResults
ORDER BY fkOwnerContentID,
         OwnerLanguageID,
         LastCheckedDate DESC
OFFSET @SkipCount ROWS FETCH NEXT @MaxResults ROWS ONLY;

-- Clean up the temporary table
DROP TABLE #TempResults;
END