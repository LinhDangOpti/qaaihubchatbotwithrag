-- #8419: Flagging PLP pages
-- This sp is used when an admin provide a new list of pages that need to be boosted in search engine. At that time, this sp will do these things:
-- 1. Remove all records that is not processed (IsBoosted = 0)
-- 2. Mark all boosted pages which ain't included in the @newPages list as IsOutdated
-- 3. Store newly provided pages that ain't found in the database
CREATE OR ALTER PROCEDURE sp_savePlpRecords
@newPages eri.udt_ContentReferenceTable READONLY
AS
BEGIN
	-- 1. Remove all records that is not processed (IsBoosted = 0)
	DELETE
	FROM eri.PrioritizedLandingPage
	WHERE IsBoosted = 0

	-- 2. Mark all boosted pages which ain't included in the @newPages list as IsOutdated
	UPDATE old
	SET old.IsOutdated = 1
	FROM  eri.PrioritizedLandingPage old
	LEFT JOIN @newPages new ON old.ContentId = new.ContentId AND old.ContentLanguage = new.ContentLanguage
	WHERE old.IsBoosted = 1 AND new.ContentId IS NULL

	-- 3. INSERT new pages that ain't found in the database
	INSERT INTO eri.PrioritizedLandingPage (ContentId, ContentLanguage)
	SELECT new.ContentId, new.ContentLanguage
	FROM @newPages new
	LEFT JOIN eri.PrioritizedLandingPage old ON new.ContentId = old.ContentId AND new.ContentLanguage = old.ContentLanguage
	WHERE old.ContentId IS NULL
END
GO

 UPDATE eri.DatabaseVersion SET [Version] = 3
 GO

