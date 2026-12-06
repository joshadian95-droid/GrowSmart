namespace GrowSmart3;   // change to match the namespace at the top of your Form2.cs

// One row of the plant list in the "New Plant" window
public record PlantTypeItem(int PlantTypeId, string CommonName, string Category,
                            int DaysMin, int DaysMax, string MaturityFrom)
{
    public int DaysAverage => (DaysMin + DaysMax) / 2;

    // This text is what the list box shows
    public override string ToString() =>
        $"{CommonName}  -  {PlantLabels.Category(Category)}  -  {DaysMin}-{DaysMax} days";
}
public record HarvestRecord(int HarvestLogId, int PlantTypeId, string PlantName, int Quantity, DateTime HarvestDate);
// One plant the user added (one card in My Plants)
public record UserPlantRow(
    int UserPlantId, string DisplayName, string CommonName, string Category,
    int Quantity, string Location, DateTime PlantingDate, DateTime ExpectedHarvestDate,
    DateTime NextWaterDate, bool IsHealthy = true, int PlantTypeId = 0);
public static class PlantLabels
{
    // Turns the database category into the wording used in the Figma design ("Type: Herbal")
    public static string Category(string category) => category switch
    {
        "herb" => "Herb",
        "vegetable" => "Vegetable",
        "fruit" => "Fruit",
        "berry" => "Berry",
        "flower" => "Flower",
        "cover-crop" => "Cover crop",
        _ => category
    };
}
