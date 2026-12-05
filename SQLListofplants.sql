USE GrowSmartDB;
GO

SELECT up.UserPlantId,
       pt.CommonName,
       up.Location,
       up.Quantity,
       up.PlantingDate,
       up.ExpectedHarvestDate,
       up.WaterEveryDays,
       up.Status,
       up.CreatedAt
FROM dbo.UserPlants AS up
JOIN dbo.PlantTypes AS pt ON pt.PlantTypeId = up.PlantTypeId
ORDER BY up.UserPlantId DESC;