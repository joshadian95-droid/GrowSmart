using System.ComponentModel;

namespace GrowSmart3;

public partial class addPlantspopup : UserControl
{
    private const int PageSize = 48;
    private static readonly string[] Categories = { "All", "Flowers", "Vegetables", "Fruits", "Herbs" };
    private string _category = "All";

    private readonly System.Windows.Forms.Timer _searchTimer = new() { Interval = 300 };
    private readonly System.Windows.Forms.Timer _scrollTimer = new() { Interval = 250 };

    private readonly Button _loadMore = new()
    {
        Width = 156,
        Height = 40,
        Margin = new Padding(8),
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(45, 69, 47),
        ForeColor = Color.White,
        Cursor = Cursors.Hand
    };

    private readonly Label _empty = new()
    {
        AutoSize = true,
        Margin = new Padding(8),
        Font = new Font("Segoe UI", 11),
        Text = "No plants found."
    };

    private int _version;
    private int _loadingVersion = -1;
    private int _loaded;
    private int _total;

    public event EventHandler? PlantAdded;

    public addPlantspopup()
    {
        InitializeComponent();
        BuildCategoryButtons();
        SetupLayout();

        txtSearch.MaxLength = 50;
        flpPlants.AutoScroll = true;
        flpPlants.WrapContents = true;
        flpPlants.FlowDirection = FlowDirection.LeftToRight;
        flpPlants.Resize += (s, e) => ApplyTileWidth();
        _loadMore.FlatAppearance.BorderSize = 0;

        txtSearch.TextChanged += (s, e) => { _searchTimer.Stop(); _searchTimer.Start(); };
        _searchTimer.Tick += async (s, e) => { _searchTimer.Stop(); await ReloadAsync(); };

        _scrollTimer.Tick += (s, e) => { _scrollTimer.Stop(); OnScrolled(); };
        flpPlants.Scroll += (s, e) => RestartScrollTimer();
        flpPlants.MouseWheel += (s, e) => RestartScrollTimer();
        flpPlants.MouseEnter += (s, e) => flpPlants.Focus();
        flpPlants.Resize += (s, e) => RestartScrollTimer();

        _loadMore.Click += async (s, e) => await LoadPageAsync(_version);

        Load += async (s, e) =>
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            await ReloadAsync();
        };

        Disposed += (s, e) => { _searchTimer.Dispose(); _scrollTimer.Dispose(); };
    }

    // ---------- layout ----------
    private void SetupLayout()
    {
        MinimumSize = new Size(360, 300);

        foreach (Control c in new Control[] { txtSearch, categoryList, flpPlants })
        {
            c.Dock = DockStyle.None;
            c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }

        Resize += (s, e) => ArrangeLayout();
        ArrangeLayout(); categoryList.FlowDirection = FlowDirection.LeftToRight;
        categoryList.WrapContents = false;
        categoryList.AutoScroll = true;      // horizontal scrolling
        categoryList.AutoSize = false;
        categoryList.Padding = new Padding(0);

        // Mouse wheel scrolls the categories sideways
        categoryList.MouseWheel += (s, e) =>
        {
            int x = -categoryList.AutoScrollPosition.X - e.Delta;
            categoryList.AutoScrollPosition = new Point(Math.Max(0, x), 0);
        };
    }

    private void ArrangeLayout()
    {
        const int pad = 4;
        int width = ClientSize.Width - pad * 2;
        categoryList.SetBounds(pad, txtSearch.Bottom + 6, width,  60);
        txtSearch.SetBounds(pad, pad, width, txtSearch.Height);
        flpPlants.SetBounds(pad, categoryList.Bottom + 6, width,
                            Math.Max(100, ClientSize.Height - categoryList.Bottom - 4 - pad));
    }

    // ---------- categories ----------
    private void BuildCategoryButtons()
    {
        categoryList.Controls.Clear();

        foreach (string name in Categories)
        {
            var btn = new Button
            {
                Text = name,
                Tag = name,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 32),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(2, 4, 2, 4),
                Padding = new Padding(8, 0, 8, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => categoryList.Focus();
            btn.Click += async (s, e) =>
            {
                if (_category == name) return;
                _category = name;
                HighlightCategory();
                await ReloadAsync();
            };

            categoryList.Controls.Add(btn);
        }
        HighlightCategory();
    }

    private void HighlightCategory()
    {
        foreach (Button b in categoryList.Controls.OfType<Button>())
        {
            bool selected = (string?)b.Tag == _category;
            b.BackColor = selected ? Color.FromArgb(45, 69, 47) : Color.WhiteSmoke;
            b.ForeColor = selected ? Color.White : Color.Black;
        }
    }

    private (string? First, string? Second) SelectedCategories()
    {
        return _category.Trim().ToLowerInvariant() switch
        {
            "flowers" or "flower" => ("flower", "flower"),
            "vegetables" or "vegetable" => ("vegetable", "vegetable"),
            "fruits" or "fruit" => ("fruit", "berry"),
            "herbs" or "herb" => ("herb", "herb"),
            _ => (null, null)
        };
    }

    // ---------- loading ----------
    private async Task ReloadAsync()
    {
        int version = ++_version;

        flpPlants.SuspendLayout();
        foreach (Control control in flpPlants.Controls.Cast<Control>().ToList())
        {
            flpPlants.Controls.Remove(control);
            if (control is addPlantslayout) control.Dispose();
        }
        flpPlants.ResumeLayout();

        _loaded = 0;
        _total = 0;
        await LoadPageAsync(version);
    }

    private async Task LoadPageAsync(int version)
    {
        if (_loadingVersion == version) return;
        _loadingVersion = version;

        try
        {
            var (category1, category2) = SelectedCategories();
            var page = await UserPlantRepository.GetPlantPageAsync(
                txtSearch.Text.Trim(), category1, category2, _loaded, PageSize);

            if (version != _version) return;

            flpPlants.SuspendLayout();
            flpPlants.Controls.Remove(_loadMore);
            flpPlants.Controls.Remove(_empty);

            foreach (var plant in page.Items)
            {
                var tile = new addPlantslayout(plant);
                tile.Margin = new Padding(4);
                tile.Width = TileWidth();
                tile.AddClicked += OnTileAdd;
                flpPlants.Controls.Add(tile);
            }

            _loaded += page.Items.Count;
            _total = page.Total;

            if (_loaded == 0)
            {
                flpPlants.Controls.Add(_empty);
            }
            else if (_loaded < _total)
            {
                _loadMore.Text = $"Load more ({_loaded:N0} of {_total:N0})";
                flpPlants.Controls.Add(_loadMore);
            }

            flpPlants.ResumeLayout();
            RestartScrollTimer();
        }
        catch (Exception ex)
        {
            if (version == _version)
                MessageBox.Show(this, "Could not load the plants.\n\n" + ex.Message, "Plants",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (_loadingVersion == version) _loadingVersion = -1;
        }
    }

    private void RestartScrollTimer()
    {
        _scrollTimer.Stop();
        _scrollTimer.Start();
    }

    private async void OnScrolled()
    {
        foreach (var tile in flpPlants.Controls.OfType<addPlantslayout>())
        {
            if (!tile.ImageRequested && flpPlants.ClientRectangle.IntersectsWith(tile.Bounds))
                _ = tile.LoadImageAsync();
        }

        int distanceToBottom = flpPlants.VerticalScroll.Maximum
                             - (flpPlants.VerticalScroll.Value + flpPlants.ClientSize.Height);
        if (_loaded < _total && distanceToBottom < 200)
            await LoadPageAsync(_version);
    }

    public event Action<PlantTypeItem>? PlantSelected;
    private void OnTileAdd(PlantTypeItem plant)
    {
        PlantSelected?.Invoke(plant);
        PlantAdded?.Invoke(this, EventArgs.Empty);
    }
    private int TileWidth()
    {
        int usable = flpPlants.ClientSize.Width - flpPlants.Padding.Horizontal;
        return Math.Max(90, usable / 2 - 10);   // 8 = left + right margin of one tile
    }

    private void ApplyTileWidth()
    {
        int w = TileWidth();
        foreach (var tile in flpPlants.Controls.OfType<addPlantslayout>())
            tile.Width = w;
    }

    // Empty handlers the designer file still points to (keep them, or you get CS0103 again)
    private void label1_Click(object? sender, EventArgs e) { }
    private void flpPlants_Paint(object? sender, PaintEventArgs e) { }
}