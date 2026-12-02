-- GrowSmart: the table that holds the plants each user adds with "+ New Plant".
-- Run on the GrowSmartDB database (New Query on GrowSmartDB, not master).
-- It is safe to run twice: it only creates the table if it does not exist yet.
--
-- NOTE: because of the foreign key below, you cannot drop and re-create dbo.PlantTypes
-- (script 02) while this table exists. If you ever re-run script 02, run this first:
--     DROP TABLE dbo.UserPlants;

USE GrowSmartDB;
GO

IF OBJECT_ID(N'dbo.UserPlants', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserPlants
    (
        UserPlantId         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserPlants PRIMARY KEY,

        -- Which plant type from the OpenPlantDB list this is
        PlantTypeId         INT NOT NULL
                            CONSTRAINT FK_UserPlants_PlantTypes REFERENCES dbo.PlantTypes (PlantTypeId),

        Nickname            NVARCHAR(100) NULL,                      -- optional, for example "Kitchen basil"
        Quantity            INT NOT NULL CONSTRAINT DF_UserPlants_Quantity DEFAULT 1
                            CONSTRAINT CK_UserPlants_Quantity CHECK (Quantity > 0),   -- the "Total" on the card
        Location            NVARCHAR(50) NOT NULL CONSTRAINT DF_UserPlants_Location DEFAULT N'Pot 1',

        PlantingDate        DATE NOT NULL,
        ExpectedHarvestDate DATE NOT NULL,                           -- planting date + average days to maturity

        WaterEveryDays      INT NOT NULL CONSTRAINT DF_UserPlants_WaterEvery DEFAULT 3
                            CONSTRAINT CK_UserPlants_WaterEvery CHECK (WaterEveryDays BETWEEN 1 AND 60),
        LastWateredDate     DATE NOT NULL,                           -- next watering = this + WaterEveryDays

        Status              NVARCHAR(20) NOT NULL CONSTRAINT DF_UserPlants_Status DEFAULT N'Growing'
                            CONSTRAINT CK_UserPlants_Status CHECK (Status IN (N'Growing', N'Harvested', N'Failed')),

        CreatedAt           DATETIME2 NOT NULL CONSTRAINT DF_UserPlants_CreatedAt DEFAULT SYSDATETIME()
    );

    CREATE INDEX IX_UserPlants_Status ON dbo.UserPlants (Status, ExpectedHarvestDate);
END
GO

-- Check: should return 0 rows the first time (no plants added yet)
SELECT COUNT(*) AS PlantsAdded FROM dbo.UserPlants;
GO