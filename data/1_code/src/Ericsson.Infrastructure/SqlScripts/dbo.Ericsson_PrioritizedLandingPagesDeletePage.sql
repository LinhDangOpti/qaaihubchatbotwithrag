CREATE PROCEDURE Ericsson_PrioritizedLandingPagesDeletePage
@pagesToBeRemoved eri.udt_ContentReferenceTable READONLY
AS
BEGIN
    DELETE tbl
    FROM eri.PrioritizedLandingPage AS tbl
             INNER JOIN @pagesToBeRemoved AS oldRecords
                        ON tbl.ContentId = oldRecords.ContentId
                            AND tbl.ContentLanguage = oldRecords.ContentLanguage
END