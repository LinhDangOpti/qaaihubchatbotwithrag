CREATE PROCEDURE [dbo].[Ericsson_LinkStatusReportGetBrokenLinks]
    @RootPageId INT,
    @SearchText NVARCHAR(MAX) = NULL,
    @HttpStatusCode NVARCHAR(10) = NULL,
    @BrokenSinceStartDate DATE = NULL,
    @BrokenSinceEndDate DATE = NULL,
    @LastCheckedStartDate DATE = NULL,
    @LastCheckedEndDate DATE = NULL,
	@ExcludedPropertyIds NVARCHAR(MAX) = NULL,
    @SkipCount INT,
    @MaxResults INT,
    @TotalCount INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Create a temporary table to store the results
CREATE TABLE #TempResults (
                              MaxLastCheckedDate DATETIME,
                              pkID INT,
                              fkOwnerContentID INT,
                              fkReferencedContentGUID UNIQUEIDENTIFIER,
                              OwnerLanguageID INT,
                              ReferencedLanguageID INT,
                              LinkURL NVARCHAR(MAX),
                              LinkType INT,
                              LinkProtocol NVARCHAR(MAX),
                              ContentLink NVARCHAR(MAX),
                              LastCheckedDate DATETIME,
                              FirstDateBroken DATETIME,
                              HttpStatusCode INT,
                              LinkStatus INT,
                              fkOwnerPropertyDefinitionID INT
);

-- Insert the results into the temporary table
INSERT INTO #TempResults
SELECT
    MaxCheckedDate.MaxLastCheckedDate,
    [pkID],
    [fkOwnerContentID],
    [fkReferencedContentGUID],
    [OwnerLanguageID],
    [ReferencedLanguageID],
    [LinkURL],
    [LinkType],
    [LinkProtocol],
    [ContentLink],
    [LastCheckedDate],
    [FirstDateBroken],
    [HttpStatusCode],
    [LinkStatus],
    [fkOwnerPropertyDefinitionID]
FROM (
    SELECT *
    FROM tblContentSoftLink
    INNER JOIN tblTree ON fkOwnerContentID = tblTree.fkChildID
    WHERE tblTree.fkParentID = @RootPageId AND LinkStatus <> 0
    AND (LinkURL LIKE '%' + @SearchText + '%' OR @SearchText IS NULL)
    AND (HttpStatusCode = CAST(@HttpStatusCode AS INT) OR @HttpStatusCode IS NULL)
    AND ([FirstDateBroken] >= @BrokenSinceStartDate OR @BrokenSinceStartDate IS NULL)
    AND ([FirstDateBroken] <= @BrokenSinceEndDate OR @BrokenSinceEndDate IS NULL)
    AND ([LastCheckedDate] >= @LastCheckedStartDate OR @LastCheckedStartDate IS NULL)
    AND ([LastCheckedDate] <= @LastCheckedEndDate OR @LastCheckedEndDate IS NULL)
    AND (
    @ExcludedPropertyIds IS NULL
    OR
    @ExcludedPropertyIds = ''
    OR
    [fkOwnerPropertyDefinitionID] NOT IN (SELECT value FROM STRING_SPLIT(@ExcludedPropertyIds, ','))
    OR
    [fkOwnerPropertyDefinitionID] IS NULL
    )
    ) AS Links
    INNER JOIN (
    SELECT fkOwnerContentID AS OwnerId, MAX(LastCheckedDate) AS MaxLastCheckedDate
    FROM tblContentSoftLink
    GROUP BY fkOwnerContentID
    ) AS MaxCheckedDate
ON MaxCheckedDate.OwnerId = Links.fkOwnerContentID

-- Set the output parameter
SELECT @TotalCount = COUNT(*) FROM #TempResults;

-- Return the paginated results
SELECT *
FROM #TempResults
ORDER BY
    MaxLastCheckedDate DESC,
    fkOwnerContentID,
    OwnerLanguageID,
    LastCheckedDate DESC
OFFSET @SkipCount ROWS FETCH NEXT @MaxResults ROWS ONLY;;

-- Clean up the temporary table
DROP TABLE #TempResults;
END