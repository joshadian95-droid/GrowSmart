using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GrowSmart3;

internal static class PlantImageService
{
    private static readonly SemaphoreSlim Gate = new(1, 1);          // one Perenual request at a time
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    private static readonly string CacheFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GrowSmart", "plant-images");

    // plant types already known to have no picture during this run
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, byte> NoPicture = new();

    // old signature still works
    public static Task<Image?> GetImageAsync(PlantTypeItem plant)
        => GetImageAsync(plant.PlantTypeId, plant.CommonName);

    public static async Task<Image?> GetImageAsync(int plantTypeId, string commonName)
    {
        if (NoPicture.ContainsKey(plantTypeId)) return null;

        try
        {
            Directory.CreateDirectory(CacheFolder);
            string file = Path.Combine(CacheFolder, plantTypeId + ".img");

            // 1. Already saved on this computer
            if (File.Exists(file))
                return FromBytes(await File.ReadAllBytesAsync(file));

            await Gate.WaitAsync();
            try
            {
                if (File.Exists(file))
                    return FromBytes(await File.ReadAllBytesAsync(file));

                // 2. Did we already ask Perenual about this plant?
                var (alreadyChecked, url) = await UserPlantRepository.GetImageCacheAsync(plantTypeId);
                
                if (!alreadyChecked)
                {
                    // "African Basil (Clove Basil)" -> "African Basil" searches better
                    string search = System.Text.RegularExpressions.Regex
                        .Replace(commonName, @"\s*\(.*?\)", "").Trim();

                    var found = await PerenualClient.FindImageAsync(search);
                    if (found.Error == null && found.Url == null && search.Contains(' '))
                    {
                        // "African Basil" -> "Basil", "Autumn Gold Swamp Sunflower" -> "Sunflower"
                        await Task.Delay(300);
                        found = await PerenualClient.FindImageAsync(search[(search.LastIndexOf(' ') + 1)..]);
                    }

                    if (found.Error != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Perenual: {commonName}: {found.Error}");
                        return null;                            // could not ask: try again another time
                    }

                    url = found.Url;
                    await UserPlantRepository.SaveImageCacheAsync(plantTypeId, url);
                    await Task.Delay(300);                      // small pause between requests
                }

                if (url == null) { NoPicture[plantTypeId] = 0; return null; }   // no picture: show the initial

                // 3. Download it and keep a copy on this computer
                byte[] bytes = await Http.GetByteArrayAsync(url);
                Image image = FromBytes(bytes);                 // throws if it is not a real picture
                await File.WriteAllBytesAsync(file, bytes);
                return image;
            }
            finally
            {
                Gate.Release();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"PlantImageService: {commonName}: {ex.Message}");
            return null;
        }
    }

    // A green square with the plant's first letter, used when there is no picture
    public static Bitmap MakeInitialImage(string name)
    {
        const int size = 110;
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(88, 130, 104));

        string trimmed = (name ?? "").Trim();
        string letter = trimmed.Length == 0 ? "?" : char.ToUpperInvariant(trimmed[0]).ToString();

        using var font = new Font("Segoe UI", 40, FontStyle.Bold);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(letter, font, Brushes.White, new RectangleF(0, 0, size, size), format);
        return bmp;
    }

    private static Image FromBytes(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var original = Image.FromStream(stream);
        return new Bitmap(original);   // an independent copy, so the stream can be closed
    }
}