CREATE PROCEDURE [dbo].[Ericsson_GetLastSuccessTimeForScheduledJob]
    @ScheduledJobId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1) [Exec]
    FROM dbo.tblScheduledItemLog
    WHERE Status = 1 
      AND fkScheduledItemId = @ScheduledJobId 
    ORDER BY pkid DESC;
END