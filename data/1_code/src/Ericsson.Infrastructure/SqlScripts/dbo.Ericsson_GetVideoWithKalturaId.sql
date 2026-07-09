CREATE PROCEDURE [dbo].[Ericsson_GetVideoWithKalturaId]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @kalturaIdPattern NVARCHAR(10) = N'[0-9][_]_%';

    SELECT DISTINCT
        c.pkID AS ContentId, 
        ct.Name AS ContentTypeName, 
        cp.LongString 
    FROM tblContentProperty AS cp
    JOIN tblContent AS c ON cp.fkContentID = c.pkID
    JOIN tblContentType AS ct ON c.fkContentTypeID = ct.pkID
    WHERE
        (
            cp.fkPropertyDefinitionID = 10581 
            AND cp.LongString LIKE '%"Value":"' + @kalturaIdPattern + '"'
        ) 
        OR
        (
            cp.fkPropertyDefinitionID = 10573
            AND cp.LongString LIKE '%"vidoid_kaltura":"' + @kalturaIdPattern
        )
        OR
        (
            cp.fkPropertyDefinitionID = 8273
            AND cp.LongString LIKE '%entry_id=' + @kalturaIdPattern
        )
        OR
        (
            cp.LongStringLength = 10
            AND cp.LongString LIKE @kalturaIdPattern
        )
    ORDER BY ContentId;
END