CREATE PROCEDURE [dbo].[Ericsson_GetQbankContentWithReference]
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL,
    @PublishedBy NVARCHAR(255) = NULL,
    @ParentId INT = 5,
    @PageNumber INT = 1,
    @PageSize INT = 20,
    @Language NVARCHAR(255) = NULL
AS
BEGIN
    SET
NOCOUNT ON;

    ------------------------------------------------------
    -- Step 1: Load reusable filters into temp tables/CTEs
    ------------------------------------------------------

    -- Create #QbankIds temp table
CREATE TABLE #QbankIds
(
    QbankContentId   INT,
    QbankId          INT,
    QbankContentGuid UNIQUEIDENTIFIER
);

-- Insert QbankContentId, QbankId, and QbankContentGuid into #QbankIds
INSERT INTO #QbankIds (QbankContentId, QbankId, QbankContentGuid)
SELECT DISTINCT c.pkID        AS QbankContentId,
                cp.Number     AS QbankId,
                c.ContentGUID AS QbankContentGuid
FROM tblContent c
         INNER JOIN tblContentProperty cp ON c.pkID = cp.fkContentID
WHERE cp.fkPropertyDefinitionID IN (886, 10576);
-- QbankId property from content types: QbankMedia, MyQbankMedia

-- CTE: IndirectContentReference from JSON fields
-- This CTE extracts references from JSON fields in tblContentProperty for specific content types (Carousel block, carousel hero block, FAQ block, and podcast page)
WITH IndirectContentReference AS (SELECT DISTINCT cp.fkContentID        AS RefContentId,
                                                  kv.[value]            AS QbankContentGuid,
                                                  cp.fkLanguageBranchID AS RefContentLanguageId
                                  FROM tblContentProperty cp
    CROSS APPLY OPENJSON(cp.LongString) AS entry -- open each object from a json array in content property value
        CROSS APPLY OPENJSON(entry.value) AS kv -- open json value of each key-value
WHERE cp.fkPropertyDefinitionID IN (10081
    , 10209
    , 11981
    , 10211)                                               -- List property of Carousel, carousel hero, faq block and podcast page
  AND kv.[key] IN ('avatar'
    , 'image'
    , 'mainImage')                                         -- name of the properties in json value
  AND TRY_CAST(kv.[value] AS UNIQUEIDENTIFIER) IS NOT NULL -- cast value into GUID
  AND cp.LongString IS NOT NULL
    )
    ,

-- CTE: DirectContentReferences via ContentLink
    DirectContentReferences AS (
SELECT DISTINCT
    c.pkID AS QbankContentId, cp.fkContentID AS RefContentId, cref.fkContentTypeID AS RefContentTypeId, cp.fkLanguageBranchID AS RefContentLanguageId
FROM tblContent c
    INNER JOIN tblContentProperty cp
ON c.pkID = cp.ContentLink
    INNER JOIN tblContent cref ON cp.fkContentID = cref.pkID -- join to get fkContentTypeID of ContentRef
WHERE c.fkContentTypeID IN (74
    , 331) -- Content types: QbankMedia, MyQbankMedia
    )
    ,

-- CTE: Merge direct and indirect references
    ContentReferences AS (
SELECT *
FROM DirectContentReferences
UNION
SELECT
    qi.QbankContentId, icr.RefContentId, cref.fkContentTypeID AS RefContentTypeId, icr.RefContentLanguageId
FROM IndirectContentReference icr
    INNER JOIN #QbankIds qi
ON icr.QbankContentGuid = qi.QbankContentGuid
    INNER JOIN tblContent cref ON cref.pkID = icr.RefContentId
    ),

    -- CTE: Tree relationship from ParentId
    RootContent AS (
SELECT fkParentID, fkChildID
FROM tblTree
WHERE fkParentID = @ParentId
    )

------------------------------------------------------
-- Step 2: Filter and collect final results
------------------------------------------------------

SELECT cr.RefContentId,
       c.pkID              AS QbankContentId,
       qi.QbankId,
       wc.Saved            AS LastChanged,
       wc.ChangedByName    AS ChangedBy,
       RTRIM(l.LanguageID) AS RefContentLanguage,
       cr.RefContentTypeId,
       COUNT(*)               OVER() AS TotalRowCount
FROM tblContent c
         INNER JOIN tblWorkContent wc ON c.pkID = wc.fkContentID
         INNER JOIN #QbankIds qi ON c.pkID = qi.QbankContentId
         INNER JOIN ContentReferences cr ON c.pkID = cr.QbankContentId
         INNER JOIN tblLanguageBranch l ON cr.RefContentLanguageId = l.pkID
         INNER JOIN RootContent rc ON cr.RefContentId = rc.fkChildID
WHERE wc.Status = 4
  AND (@StartDate IS NULL OR wc.Saved >= @StartDate)
  AND (@EndDate IS NULL OR wc.Saved < @EndDate)
  AND (@PublishedBy IS NULL OR wc.ChangedByName = @PublishedBy)
  AND (@Language IS NULL OR l.LanguageID = @Language)
ORDER BY wc.Saved DESC
OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;

------------------------------------------------------
-- Step 4: Cleanup
------------------------------------------------------
DROP TABLE #QbankIds;
END
