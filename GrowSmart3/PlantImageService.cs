namespace GrowSmart3;   // change to match the namespace at the top of your Form2.cs

// Gets a plant's picture: from this computer if it was saved before, otherwise from Perenual.
// Returns null when there is no picture, and the caller then keeps the initial letter.
internal static class PlantImageService
{
    private static readonly SemaphoreSlim Gate = new(1, 1);          // one Perenual request at a time
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    private static readonly string CacheFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GrowSmart", "plant-images");

    public static async Task<Image?> GetImageAsync(PlantTypeItem plant)
    {
        try
        {
            Directory.CreateDirectory(CacheFolder);
            string file = Path.Combine(CacheFolder, plant.PlantTypeId + ".img");

            // 1. Already saved on this computer
            if (File.Exists(file))
                return FromBytes(await File.ReadAllBytesAsync(file));

            await Gate.WaitAsync();
            try
            {
                if (File.Exists(file))
                    return FromBytes(await File.ReadAllBytesAsync(file));

                // 2. Did we already ask Perenual about this plant?
                var (alreadyChecked, url) = await UserPlantRepository.GetImageCacheAsync(plant.PlantTypeId);

                if (!alreadyChecked)
                {
                    var found = await PerenualClient.FindImageAsync(plant.CommonName);
                    if (found.Error != null) return null;      // could not ask: try again another time

                    url = found.Url;
                    await UserPlantRepository.SaveImageCacheAsync(plant.PlantTypeId, url);
                    await Task.Delay(300);                      // small pause between requests
                }

                if (url == null) return null;                   // no picture: show the initial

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
        catch
        {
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
