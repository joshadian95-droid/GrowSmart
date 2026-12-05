using System.Text.RegularExpressions;

namespace GrowSmart3;

public partial class addPlantslayout : UserControl
{
    private readonly PlantTypeItem _plant;

    public bool ImageRequested { get; private set; }
    public event Action<PlantTypeItem>? AddClicked;

    public addPlantslayout(PlantTypeItem plant)
    {
        InitializeComponent();
        _plant = plant;

        // Keep the controls centered when the tile width changes
        picPlant.Anchor = lblName.Anchor = lblCategory.Anchor = btnAdd.Anchor = AnchorStyles.Top;

        string commonName = CleanName(plant.CommonName);

        lblName.AutoSize = false;
        lblName.AutoEllipsis = false;
        lblName.TextAlign = ContentAlignment.MiddleCenter;
        lblName.Text = commonName;

        lblCategory.AutoSize = false;
        lblCategory.TextAlign = ContentAlignment.MiddleCenter;
        lblCategory.Text = Capitalize(plant.Category);

        picPlant.SizeMode = PictureBoxSizeMode.Zoom;
        picPlant.Image = MakeInitialImage(commonName);   // placeholder until a real picture loads

        btnAdd.Text = "+ Add";
        btnAdd.Click += (s, e) => AddClicked?.Invoke(_plant);

        Resize += (s, e) => CenterContent();
        CenterContent();
    }

    private void CenterContent()
    {
        picPlant.Left = (Width - picPlant.Width) / 2;
        lblName.SetBounds(0, lblName.Top, Width, lblName.Height);
        lblCategory.SetBounds(0, lblCategory.Top, Width, lblCategory.Height);
        btnAdd.Left = (Width - btnAdd.Width) / 2;
        FitNameText();
    }

    // "0900 Ziraat Cherry" -> "Ziraat Cherry", "119-40B Harrow Delight" -> "Harrow Delight"
    private static string CleanName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "";

        // 1. Remove anything inside parentheses, including the brackets
        string text = Regex.Replace(name, @"\s*\([^)]*\)", "");

        // 2. Remove an unclosed bracket and everything after it, e.g. "Tomato (Solanum"
        int open = text.IndexOf('(');
        if (open >= 0) text = text[..open];

        // 3. Drop leading code words that contain digits, e.g. "0900" or "119-40B"
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var kept = words.Where(w => !w.Any(char.IsDigit)).ToArray();

        string result = kept.Length > 0 ? string.Join(' ', kept) : text.Trim();
        return result.Trim();
    }

    private static string Capitalize(string? text) =>
        string.IsNullOrWhiteSpace(text) ? "" : char.ToUpper(text[0]) + text[1..];

    // A green square with the first letter of the plant
    private Image MakeInitialImage(string name)
    {
        int w = Math.Max(picPlant.Width, 60);
        int h = Math.Max(picPlant.Height, 60);
        string letter = string.IsNullOrWhiteSpace(name) ? "?" : name.Trim()[0].ToString().ToUpper();

        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(88, 130, 105));
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        using var font = new Font("Segoe UI", h * 0.4f, FontStyle.Bold, GraphicsUnit.Pixel);
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        g.DrawString(letter, font, Brushes.White, new RectangleF(0, 0, w, h), format);
        return bmp;
    }

    public async Task LoadImageAsync()
    {
        if (ImageRequested) return;
        ImageRequested = true;

        try
        {
            // Put your existing image loading here (the PlantImageService call you already use).
            // It must produce an Image, or null when no picture exists.
            Image? img = null;   // <-- replace null with your existing call

            if (img != null)
            {
                var old = picPlant.Image;
                picPlant.Image = img;
                old?.Dispose();
            }
            // if img is null, the letter placeholder simply stays
        }
        catch
        {
            // keep the letter placeholder
        }
    }
    private void FitNameText()
    {
        float size = 10.0f;                       // starting font size
        var area = new Size(lblName.Width, int.MaxValue);

        while (size > 6.5f)
        {
            using var font = new Font(lblName.Font.FontFamily, size, lblName.Font.Style);
            Size needed = TextRenderer.MeasureText(lblName.Text, font, area,
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);

            if (needed.Height <= lblName.Height)
            {
                lblName.Font = (Font)font.Clone();
                return;
            }
            size -= 0.5f;
        }
        lblName.Font = new Font(lblName.Font.FontFamily, 6.5f, lblName.Font.Style);
    }
}