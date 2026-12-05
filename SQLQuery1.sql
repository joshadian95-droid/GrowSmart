SELECT DISTINCT pt.PlantTypeId, pt.CommonName, pt.ImageChecked, pt.ImageUrl
FROM dbo.UserPlants AS up
JOIN dbo.PlantTypes AS pt ON pt.PlantTypeId = up.PlantTypeId
WHERE up.Status = N'Growing';