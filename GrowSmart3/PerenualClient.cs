using System.Net;
using System.Text.Json;

namespace GrowSmart3;   // change to match the namespace at the top of your Form2.cs

// Url   = the picture link, or null if Perenual has no picture for this plant.
// Error = set when we could not get an answer (so the result must NOT be remembered).
public record ImageLookup(string? Url, string? Error);

internal static class PerenualClient
{
    // true  = if there is no exact name match, use the first result that has a picture
    // false = only use a picture when the name matches exactly (fewer pictures, fewer wrong ones)
    private const bool AllowClosestMatch = true;
    
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("https://perenual.com/api/v2/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    // After the daily limit or a bad key, stop asking until the app is restarted
    public static bool Disabled { get; private set; }
    public static string? DisabledReason { get; private set; }

    public static bool HasKey =>
        !string.IsNullOrWhiteSpace(Secrets.PerenualKey) && Secrets.PerenualKey != "YOUR_KEY_HERE";

    public static async Task<ImageLookup> FindImageAsync(string commonName)
    {
        if (!HasKey) return new ImageLookup(null, "No Perenual key. Add it in Secrets.cs.");
        if (Disabled) return new ImageLookup(null, DisabledReason);

        try
        {
            using var response = await Http.GetAsync(
                $"species-list?key={Uri.EscapeDataString(Secrets.PerenualKey)}&q={Uri.EscapeDataString(commonName)}");

            if (response.StatusCode == HttpStatusCode.Forbidden)
                return new ImageLookup(null, null);   // this plant isn't on the plan: no picture, keep going

            if (response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.Unauthorized)
            {
                Disabled = true;
                DisabledReason = response.StatusCode == HttpStatusCode.TooManyRequests
                    ? "Perenual request limit reached."
                    : "Perenual rejected the key.";
                return new ImageLookup(null, DisabledReason);
            }

            if (!response.IsSuccessStatusCode)
                return new ImageLookup(null, $"Perenual returned error {(int)response.StatusCode}.");

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                return new ImageLookup(null, null);   // Perenual answered, but nothing usable

            string? closest = null;
            foreach (var item in data.EnumerateArray())
            {
                string? url = GetImageUrl(item);
                if (url == null) continue;

                string? name = GetString(item, "common_name");
                if (name != null && (string.Equals(name, commonName, StringComparison.OrdinalIgnoreCase)
                                  || name.Contains(commonName, StringComparison.OrdinalIgnoreCase)
                                  || commonName.Contains(name, StringComparison.OrdinalIgnoreCase)))
                    return new ImageLookup(url, null);

                closest ??= url;
            }

            return new ImageLookup(AllowClosestMatch ? closest : null, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return new ImageLookup(null, "Perenual lookup failed: " + ex.Message);
        }
    }

    // default_image can be null. Free keys can also get a placeholder "upgrade" picture
    // for plants outside their plan, so any link containing "upgrade" is ignored.
    private static string? GetImageUrl(JsonElement item)
    {
        if (!item.TryGetProperty("default_image", out var image) || image.ValueKind != JsonValueKind.Object)
            return null;

        foreach (string name in new[] { "small_url", "thumbnail", "medium_url", "regular_url" })
        {
            string? url = GetString(image, name);
            if (!string.IsNullOrWhiteSpace(url) && !url.Contains("upgrade", StringComparison.OrdinalIgnoreCase))
                return url;
        }
        return null;
    }

    private static string? GetString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
