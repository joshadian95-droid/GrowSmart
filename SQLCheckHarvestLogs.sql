SELECT up.UserPlantId, pt.CommonName, up.Quantity, up.Status
FROM dbo.UserPlants up
JOIN dbo.PlantTypes pt ON pt.PlantTypeId = up.PlantTypeId
WHERE pt.CommonName LIKE N'Tulip%';

SELECT * FROM dbo.HarvestLogs;