CREATE PROCEDURE [dbo].[Ericsson_LinkStatusReportGetContentRefForBrokenLink]
    @BrokenLink NVARCHAR(100),
    @RootPageId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
		fkOwnerContentID, 
		OwnerLanguageID
    FROM tblContentSoftlink
    INNER JOIN tblTree ON tblContentSoftlink.fkOwnerContentID = tblTree.fkChildID
    WHERE 
		LinkURL = @BrokenLink
		AND fkParentID = @RootPageId
		AND LinkStatus <> 0;
END