CREATE PROCEDURE Ericsson_MarketplaceResetTables
AS
BEGIN
    DELETE FROM [eri].[MarketplaceProductFeatureValue];
    DBCC CHECKIDENT ('[eri].[MarketplaceProductFeatureValue]', RESEED, 0);

    DELETE FROM [eri].[MarketplaceFeatureValue];
    DBCC CHECKIDENT ('[eri].[MarketplaceFeatureValue]', RESEED, 0);

    DELETE FROM [eri].[MarketplaceFeature];
    DBCC CHECKIDENT ('[eri].[MarketplaceFeature]', RESEED, 0);
END