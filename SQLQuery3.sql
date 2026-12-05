USE GrowSmartDB;
GO

IF COL_LENGTH(N'dbo.PlantTypes', N'ImageUrl') IS NULL
    ALTER TABLE dbo.PlantTypes ADD ImageUrl NVARCHAR(500) NULL;
GO

IF COL_LENGTH(N'dbo.PlantTypes', N'ImageChecked') IS NULL
    ALTER TABLE dbo.PlantTypes ADD ImageChecked BIT NOT NULL
        CONSTRAINT DF_PlantTypes_ImageChecked DEFAULT 0;
GO

-- Check: Checked should be 0 the first time
SELECT COUNT(*) AS TotalPlants, SUM(CAST(ImageChecked AS INT)) AS Checked FROM dbo.PlantTypes;
GO