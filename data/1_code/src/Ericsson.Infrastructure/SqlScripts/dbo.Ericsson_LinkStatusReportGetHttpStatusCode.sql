CREATE PROCEDURE [dbo].[Ericsson_LinkStatusReportGetHttpStatusCode]

AS

BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT [HttpStatusCode] 
	FROM [tblContentSoftlink] 
	WHERE LinkStatus <> 0 
	ORDER BY [HttpStatusCode]
END