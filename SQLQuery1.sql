SELECT CommonName, Category, DaysToMaturityMin, DaysToMaturityMax, MaturityFrom
FROM dbo.vw_PlantsWithHarvestDays
WHERE CommonName LIKE N'%lettuce%'
ORDER BY CommonName;