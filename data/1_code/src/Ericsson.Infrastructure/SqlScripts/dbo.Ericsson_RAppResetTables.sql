CREATE PROCEDURE Ericsson_RAppResetTables
AS
BEGIN
    DELETE FROM [eri].[rAppProductFilterValue];
    DBCC CHECKIDENT ('[eri].[rAppProductFilterValue]', RESEED, 0);
    
    DELETE FROM [eri].[rAppFilterValue];
    DBCC CHECKIDENT ('[eri].[rAppFilterValue]', RESEED, 0);
    
    DELETE FROM [eri].[rAppFilter];
    DBCC CHECKIDENT ('[eri].[rAppFilter]', RESEED, 0);
END