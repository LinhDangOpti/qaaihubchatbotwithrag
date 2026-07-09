CREATE PROCEDURE [dbo].[Ericsson_GetFailedJobs]
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        log.Status,
        log.Text, 
        log.[Exec], 
        log.Duration, 
        log.Server, 
        log.[Trigger],
        item.pkId as ScheduleJobGuid,
        item.Name as ScheduleJobName
    FROM dbo.tblScheduledItemLog log
    INNER JOIN dbo.tblScheduledItem item ON item.pkId = log.fkScheduledItemId
    WHERE 
        log.Status != 1 AND log.Status != 3 AND item.LastStatus != 1
        AND log.[Exec] > @FromDate 
        AND log.[Exec] < @ToDate
    ORDER BY log.[Exec] DESC
END