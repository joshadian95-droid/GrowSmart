using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;

namespace GrowSmart3;   // change to match the namespace at the top of your Form2.cs

// One page of plants for the browser, plus how many plants match in total
public record PlantPage(List<PlantTypeItem> Items, int Total);


// This file REPLACES the earlier UserPlantRepository.cs. It keeps the old methods and adds three new ones.
public static class UserPlantRepository

{
    public static event Action<List<UserPlantRow>>? PlantsLoaded;
    public static event Action? HarvestsChanged;
    
    public static event Action? PlantsChanged;
    public static event Action<int, bool>? HealthChanged;   // plant id, isHealthy
    // ---------- Used by the plant browser (new) ----------

    // One page of plants for a category and search text. category1/category2 = null means all categories.
    public static async Task<PlantPage> GetPlantPageAsync(string text, string? category1, string? category2,
                                                          int skip, int take)
    {
        const string sql = @"
    SELECT COUNT(*)
    FROM dbo.PlantTypes
    WHERE DaysToMaturityMin > 0 AND DaysToMaturityMax > 0
      AND (@cat1 IS NULL OR Category IN (@cat1, @cat2))
      AND CommonName LIKE @pattern ESCAPE N'\';

    SELECT PlantTypeId, CommonName, Category, DaysToMaturityMin, DaysToMaturityMax, MaturityFrom
    FROM dbo.PlantTypes
    WHERE DaysToMaturityMin > 0 AND DaysToMaturityMax > 0
      AND (@cat1 IS NULL OR Category IN (@cat1, @cat2))
      AND CommonName LIKE @pattern ESCAPE N'\'
    ORDER BY CASE WHEN CommonName LIKE @prefix ESCAPE N'\' THEN 0 ELSE 1 END, CommonName, PlantTypeId
    OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;";

        string escaped = EscapeLike(text);

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@cat1", SqlDbType.NVarChar, 20).Value = (object?)category1 ?? DBNull.Value;
        cmd.Parameters.Add("@cat2", SqlDbType.NVarChar, 20).Value = (object?)(category2 ?? category1) ?? DBNull.Value;
        cmd.Parameters.Add("@pattern", SqlDbType.NVarChar, 250).Value = "%" + escaped + "%";
        cmd.Parameters.Add("@prefix", SqlDbType.NVarChar, 250).Value = escaped + "%";
        cmd.Parameters.Add("@skip", SqlDbType.Int).Value = skip;
        cmd.Parameters.Add("@take", SqlDbType.Int).Value = take;

        await using var reader = await cmd.ExecuteReaderAsync();

        int total = 0;
        if (await reader.ReadAsync()) total = reader.GetInt32(0);

        var items = new List<PlantTypeItem>();
        await reader.NextResultAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new PlantTypeItem(
                reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetInt32(3), reader.GetInt32(4),
                reader.IsDBNull(5) ? "" : reader.GetString(5)));
        }
        return new PlantPage(items, total);
    }

    // Has Perenual already been asked about this plant, and what picture link did it give?
    public static async Task<(bool Checked, string? Url)> GetImageCacheAsync(int plantTypeId)
    {
        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(
            "SELECT ImageChecked, ImageUrl FROM dbo.PlantTypes WHERE PlantTypeId = @id", conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = plantTypeId;

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return (false, null);

        return (reader.GetBoolean(0), reader.IsDBNull(1) ? null : reader.GetString(1));
    }

    public static async Task SaveImageCacheAsync(int plantTypeId, string? url)
    {
        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(
            "UPDATE dbo.PlantTypes SET ImageUrl = @url, ImageChecked = 1 WHERE PlantTypeId = @id", conn);
        cmd.Parameters.Add("@url", SqlDbType.NVarChar, 500).Value = (object?)url ?? DBNull.Value;
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = plantTypeId;

        await cmd.ExecuteNonQueryAsync();
    }

    // ---------- Used by the New Plant window and My Plants (from before) ----------

    public static async Task<List<PlantTypeItem>> SearchPlantTypesAsync(string text, string category)
    {
        const string sql = @"
    SELECT TOP 100 PlantTypeId, CommonName, Category, DaysToMaturityMin, DaysToMaturityMax, MaturityFrom
    FROM dbo.vw_PlantsWithHarvestDays
    WHERE (@category = N'All' OR Category = @category)
      AND (@text = N'' OR CommonName LIKE N'%' + @text + N'%' ESCAPE N'\')
    ORDER BY CASE WHEN CommonName LIKE @text + N'%' ESCAPE N'\' THEN 0 ELSE 1 END, CommonName;";

        var items = new List<PlantTypeItem>();

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@category", SqlDbType.NVarChar, 20).Value = category;
        cmd.Parameters.Add("@text", SqlDbType.NVarChar, 250).Value = EscapeLike(text);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new PlantTypeItem(
                reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetInt32(3), reader.GetInt32(4),
                reader.IsDBNull(5) ? "" : reader.GetString(5)));
        }
        return items;
    }

    // Saves a new plant. The expected harvest date is worked out in SQL from the plant type.
    public static async Task AddAsync(int plantTypeId, string? nickname, int quantity, string location,
                                      DateTime plantingDate, int waterEveryDays)
    {
        const string sql = @"
INSERT INTO dbo.UserPlants
    (PlantTypeId, Nickname, Quantity, Location, PlantingDate, ExpectedHarvestDate, WaterEveryDays, LastWateredDate)
SELECT PlantTypeId, @nickname, @quantity, @location, @planting,
       DATEADD(DAY, (DaysToMaturityMin + DaysToMaturityMax) / 2, @planting),
       @every, @planting
FROM dbo.vw_PlantsWithHarvestDays
WHERE PlantTypeId = @typeId;";

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@nickname", SqlDbType.NVarChar, 100).Value = (object?)nickname ?? DBNull.Value;
        cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
        cmd.Parameters.Add("@location", SqlDbType.NVarChar, 50).Value = location;
        cmd.Parameters.Add("@planting", SqlDbType.Date).Value = plantingDate.Date;
        cmd.Parameters.Add("@every", SqlDbType.Int).Value = waterEveryDays;
        cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = plantTypeId;

        int rows = await cmd.ExecuteNonQueryAsync();
        if (rows == 0)
            throw new InvalidOperationException("That plant type was not found in the database.");
        await ReloadAsync();   // so that the My Plants section updates automatically
    }

    // The plants shown in the My Plants section (newest first)
    public static async Task<List<UserPlantRow>> GetGrowingAsync()
    {
        const string sql = @"
    SELECT up.UserPlantId,
           COALESCE(NULLIF(up.Nickname, N''), pt.CommonName) AS DisplayName,
           pt.CommonName, pt.Category, up.Quantity, up.Location,
           up.PlantingDate, up.ExpectedHarvestDate,
           DATEADD(DAY, up.WaterEveryDays, up.LastWateredDate) AS NextWaterDate,
           up.IsHealthy,
           up.PlantTypeId
    FROM dbo.UserPlants AS up
    JOIN dbo.PlantTypes AS pt ON pt.PlantTypeId = up.PlantTypeId
    WHERE up.Status = N'Growing'
    ORDER BY up.CreatedAt DESC, up.UserPlantId DESC;";

        var rows = new List<UserPlantRow>();

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            rows.Add(new UserPlantRow(
                reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                reader.GetInt32(4), reader.GetString(5),
                reader.GetDateTime(6), reader.GetDateTime(7), reader.GetDateTime(8),
                reader.GetBoolean(9),
                reader.GetInt32(10)));
        }
        return rows;
    }

    // Stops characters such as % and _ in the search box from acting as wildcards
    private static string EscapeLike(string text) =>
        text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[");

    public static async Task<DateTime?> GetExpectedHarvestAsync(int userPlantId)
    {
        const string sql = "SELECT ExpectedHarvestDate FROM dbo.UserPlants WHERE UserPlantId = @id";

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = userPlantId;

        object? result = await cmd.ExecuteScalarAsync();
        return result == null || result == DBNull.Value ? null : Convert.ToDateTime(result);
    }
    public static async Task<int> GetNextPlotNumberAsync()
    {
        const string sql = @"
        SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(Location, 6, 10) AS INT)), 0) + 1
        FROM dbo.UserPlants
        WHERE Location LIKE N'Plot [0-9]%';";

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
    // Saved plots, plus any plot already used by a plant
    public static async Task<List<string>> GetPlotNamesAsync()
    {
        const string sql = @"
        SELECT Name FROM dbo.Plots
        UNION
        SELECT DISTINCT Location FROM dbo.UserPlants WHERE Location LIKE N'Plot%'
        ORDER BY 1;";

        var names = new List<string>();
        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) names.Add(reader.GetString(0));
        return names;
    }

    public static async Task AddPlotAsync(string name)
    {
        const string sql = @"
    IF NOT EXISTS (SELECT 1 FROM dbo.Plots WHERE Name = @name)
    INSERT INTO dbo.Plots (Name) VALUES (@name);";

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = name;
        await cmd.ExecuteNonQueryAsync();
    }
    public static async Task<int> GetNextPotNumberAsync()
    {
        const string sql = @"
    SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(Location, 5, 10) AS INT)), 0) + 1
    FROM dbo.UserPlants
    WHERE Location LIKE N'Pot [0-9]%';";

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
    public static async Task SetHealthAsync(int userPlantId, bool isHealthy)
    {
        const string sql = "UPDATE dbo.UserPlants SET IsHealthy = @healthy WHERE UserPlantId = @id;";

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@healthy", SqlDbType.Bit).Value = isHealthy;
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = userPlantId;
        await cmd.ExecuteNonQueryAsync();
        HealthChanged?.Invoke(userPlantId, isHealthy);
    }
    public static async Task AddHarvestAsync(UserPlantRow row, int quantity)
    {
        const string sql = @"
INSERT INTO dbo.HarvestLogs (UserPlantId, PlantTypeId, PlantName, Quantity, HarvestDate)
VALUES (@userPlantId, @typeId, @name, @qty, @date);";

        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@userPlantId", SqlDbType.Int).Value = row.UserPlantId;
        cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = row.PlantTypeId;
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = row.DisplayName;
        cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
        cmd.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Today;
        await cmd.ExecuteNonQueryAsync();

        HarvestsChanged?.Invoke();
        await ReloadAsync();          // the plant leaves the Growing lists on every screen
    }

    public static async Task<List<HarvestRecord>> GetHarvestsAsync()
    {
        const string sql = @"
    SELECT TOP 200 HarvestLogId, PlantTypeId, PlantName, Quantity, HarvestDate
    FROM dbo.HarvestLogs
    ORDER BY HarvestDate DESC, HarvestLogId DESC;";

        var list = new List<HarvestRecord>();
        await using var conn = new SqlConnection(Db.ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(new HarvestRecord(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2),
                                       reader.GetInt32(3), reader.GetDateTime(4)));
        return list;
    }
    public static async Task ReloadAsync()
    {
        var rows = await GetGrowingAsync();
        PlantsLoaded?.Invoke(rows);
    }

}