namespace GrowSmart3;   // change to match the namespace at the top of your Form2.cs

// One plant card in the plant browser: picture (or initial), name, category and an Add button.
public class PlantTile : TableLayoutPanel
{
    private static readonly Color Dark = Color.FromArgb(45, 69, 47);
    private static readonly ToolTip Tip = new();

    private readonly PlantTypeItem _plant;
    private readonly PictureBox _picture;

    public bool ImageRequested { get; private set; }
    public event Action<PlantTypeItem>? AddClicked;

    public PlantTile(PlantTypeItem plant)
    {
        _plant = plant;

        Size = new Size(156, 236);
        Margin = new Padding(8);
        Padding = new Padding(8);
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        ColumnCount = 1;
        RowCount = 4;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        RowStyles.Add(new RowStyle(SizeType.Absolute, 112));   // picture
        RowStyles.Add(new RowStyle(SizeType.Absolute, 44));    // name
        RowStyles.Add(new RowStyle(SizeType.Absolute, 24));    // category
        RowStyles.Add(new RowStyle(SizeType.Percent, 100));    // button

        // The picture box starts with the plant's initial, and shows the real picture if one is found
        _picture = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            
        };
        _picture.Image = PlantImageService.MakeInitialImage(plant.CommonName);
        // "label1": the plant's name
        var name = new Label
        {
            Text = plant.CommonName,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Dark
        };

        // "label2": the category
        var category = new Label
        {
            Text = PlantLabels.Category(plant.Category),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.DimGray
        };

        var add = new Button
        {
            Text = "+ Add",
            Dock = DockStyle.Fill,
            Margin = new Padding(14, 4, 14, 2),
            FlatStyle = FlatStyle.Flat,
            BackColor = Dark,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        add.FlatAppearance.BorderSize = 0;
        add.Click += (s, e) => AddClicked?.Invoke(_plant);

        Tip.SetToolTip(name, plant.CommonName);   // full name when the mouse rests on a long one

        Controls.Add(_picture, 0, 0);
        Controls.Add(name, 0, 1);
        Controls.Add(category, 0, 2);
        Controls.Add(add, 0, 3);
    }

    // Called when the tile is on screen. If there is no picture, the initial stays.
    public async Task LoadImageAsync()
    {
        if (ImageRequested) return;
        ImageRequested = true;

        Image? image = await PlantImageService.GetImageAsync(_plant);
        if (image == null) return;

        if (IsDisposed)
        {
            image.Dispose();
            return;
        }

        var old = _picture.Image;
        _picture.Image = image;
        old?.Dispose();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _picture.Image?.Dispose();
        base.Dispose(disposing);
    }
}
