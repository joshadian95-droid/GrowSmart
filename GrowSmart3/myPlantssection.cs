using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class myPlantssection : UserControl
    {
        private readonly ScaleHelper _scaler;          // scales the whole section
        private const int InfoDesignX = 410;           // your original popup position
        private const int InfoDesignY = 90;
        private Image backgroundImage;
        private plantsInfo? _info;
        private bool _infoAnimating;
        private plantsGallery? _gallery;
        private List<UserPlantRow> _rows = new();
        private plantsCategorylist? _categoryPopup;
        private string _filter = "All";

        public myPlantssection()
        {
            InitializeComponent();
            DoubleBuffered = true;
           
            // capture the design-time layout BEFORE anything resizes the control
            _scaler = new ScaleHelper(this);

            flpPlantslist.FlowDirection = FlowDirection.TopDown;
            flpPlantslist.WrapContents = false;
            flpPlantslist.AutoScroll = true;

            Load += async (s, e) => await LoadAsync();
            UserPlantRepository.PlantsLoaded += OnPlantsLoaded;
            Disposed += (s, e) => UserPlantRepository.PlantsLoaded -= OnPlantsLoaded;
            UserPlantRepository.HealthChanged += OnHealthChanged;
            Disposed += (s, e) => UserPlantRepository.HealthChanged -= OnHealthChanged;
            btnPlantcategories.Click += (s, e) => TogglePopup();
            Click += (s, e) => { if (_categoryPopup != null) _categoryPopup.Visible = false; };
            flpPlantslist.Click += (s, e) => { if (_categoryPopup != null) _categoryPopup.Visible = false; };
            // constructor
            UserPlantRepository.WateredChanged += OnWatered;
            Disposed += (s, e) => UserPlantRepository.WateredChanged -= OnWatered;
            Resize += (s, e) => ScaleSection();
            flpPlantslist.Resize += (s, e) => FitWidth(flpPlantslist);
        }
        private static Bitmap SetOpacity(Image image, float opacity)
        {
            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (ImageAttributes attributes = new ImageAttributes())
            {
                ColorMatrix matrix = new ColorMatrix { Matrix33 = opacity };
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                g.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height),
                            0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
            return bmp;
        }
        // ---------- scaling ----------

        private void ScaleSection()
        {
            bool changed = _scaler.Apply(ClientSize);

            if (changed)
            {
                _gallery?.ApplyScale(_scaler.Scale);
                RescaleCards();
                if (_info != null) CardScaler.Apply(_info, _scaler.Scale);
                if (_categoryPopup != null) CardScaler.Apply(_categoryPopup, _scaler.Scale);
            }

            FitWidth(flpPlantslist);
            PositionInfo();
            PositionCategoryPopup();
        }

        private void RescaleCards()
        {
            flpPlantslist.SuspendLayout();
            foreach (Control card in flpPlantslist.Controls)
                CardScaler.Apply(card, _scaler.Scale);
            flpPlantslist.ResumeLayout(true);
        }

        private void FitWidth(FlowLayoutPanel flp)
        {
            int bar = flp.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
            int inner = flp.ClientSize.Width - flp.Padding.Horizontal - bar;

            flp.SuspendLayout();
            foreach (Control c in flp.Controls)
            {
                int w = Math.Max(50, inner - c.Margin.Horizontal);
                c.MinimumSize = Size.Empty;
                c.MaximumSize = Size.Empty;
                c.Width = w;
                c.MinimumSize = c.MaximumSize = c.Size;
            }
            flp.ResumeLayout(true);
        }

        private Point InfoTarget()
        {
            int x = (int)(InfoDesignX * _scaler.FX);
            int y = (int)(InfoDesignY * _scaler.FY);
            if (_info != null)
            {
                x = Math.Clamp(x, 0, Math.Max(0, ClientSize.Width - _info.Width));
                y = Math.Clamp(y, 0, Math.Max(0, ClientSize.Height - _info.Height));
            }
            return new Point(x, y);
        }

        private void PositionInfo()
        {
            if (_info is { Visible: true } && !_infoAnimating)
                _info.Location = InfoTarget();
        }

        private void PositionCategoryPopup()
        {
            if (_categoryPopup is not { Visible: true }) return;

            // just under the button, whatever the button's parent is
            _categoryPopup.Location = PointToClient(btnPlantcategories.Parent!.PointToScreen(
                new Point(btnPlantcategories.Left, btnPlantcategories.Bottom + 4)));
        }

        // ---------- loading ----------

        public async Task LoadAsync()
        {
            try
            {
                var rows = await UserPlantRepository.GetGrowingAsync();
                _rows = rows;
                ApplyFilter();
                if (_categoryPopup is { Visible: true }) _categoryPopup.SetData(rows);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not load plants");
            }
        }

        private void OnHealthChanged(int userPlantId, bool isHealthy)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(() =>
            {
                var card = flpPlantslist.Controls.OfType<allPlantslayout>()
                                        .FirstOrDefault(c => c.UserPlantId == userPlantId);
                card?.SetCondition(isHealthy);
            }));
        }

        private void TogglePopup()
        {
            if (_categoryPopup == null)
            {
                _categoryPopup = new plantsCategorylist { Visible = false };
                _categoryPopup = new plantsCategorylist { Visible = false };
                CardScaler.Apply(_categoryPopup, _scaler.Scale);   // first call captures the design size

                _categoryPopup.CategorySelected += key =>
                {
                    _filter = key;
                    ApplyFilter();
                    _categoryPopup.Visible = false;
                };
                Controls.Add(_categoryPopup);
            }

            if (_categoryPopup.Visible) { _categoryPopup.Visible = false; return; }

            _categoryPopup.SetData(_rows);
            _categoryPopup.Visible = true;     // PositionCategoryPopup only works when visible
            PositionCategoryPopup();
            _categoryPopup.BringToFront();
        }

        private void ApplyFilter()
        {
            HidePlantInfo();
            var shown = _rows.Where(r => plantsCategorylist.Matches(r, _filter)).ToList();

            flpPlantslist.SuspendLayout();
            foreach (Control c in flpPlantslist.Controls.Cast<Control>().ToList())
            {
                flpPlantslist.Controls.Remove(c);
                c.Dispose();
            }

            foreach (var row in shown)
            {
                var card = new allPlantslayout();
                card.SetPlant(row);
                card.PlantClicked += ShowPlantInfo;
                flpPlantslist.Controls.Add(card);
            }
            flpPlantslist.ResumeLayout();

            RescaleCards();                 // new cards get the current scale
            FitWidth(flpPlantslist);        // and the current width

            lbPlantscategory.Text = _filter == "All" ? "All Plants" : plantsCategorylist.TitleFor(_filter);
        }

        private void OnPlantsLoaded(List<UserPlantRow> rows)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(new Action(() => ApplyRows(rows)));
            else ApplyRows(rows);
        }

        private void ApplyRows(List<UserPlantRow> rows)
        {
            _rows = rows;
            ApplyFilter();
            if (_categoryPopup is { Visible: true }) _categoryPopup.SetData(rows);
        }

        // ---------- plant info popup ----------

        private async void ShowPlantInfo(UserPlantRow row)
        {
            if (_infoAnimating) return;

            if (_info == null)
            {
                _info = new plantsInfo { Visible = false };
                CardScaler.Apply(_info, _scaler.Scale);
                _info.AlbumRequested += ShowGallery;

                _info.Click += (s, e) => HidePlantInfo();
                foreach (Control c in _info.Controls)
                    if (!_info.IsAlbumControl(c))
                        c.Click += (s, e) => HidePlantInfo();
                Controls.Add(_info);
            }

            _info.SetPlant(row);

            Point target = InfoTarget();

            _infoAnimating = true;
            try
            {
                _info.Location = new Point(target.X, ClientSize.Height);   // start below the section
                _info.Visible = true;
                _info.BringToFront();

                int from = _info.Top;
                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (sw.ElapsedMilliseconds < 250)
                {
                    double t = sw.ElapsedMilliseconds / 250.0;
                    _info.Top = from + (int)((target.Y - from) * (1 - Math.Pow(1 - t, 3)));
                    await Task.Delay(10);
                }
                _info.Top = target.Y;
            }
            finally { _infoAnimating = false; }
        }
        private void ShowGallery()
        {
            if (_info == null) return;

            if (_gallery == null)
            {
                _gallery = new plantsGallery { Visible = false, Dock = DockStyle.None };
                _gallery.BackRequested += HideGallery;
                Controls.Add(_gallery);
            }

            _gallery.Bounds = _info.Bounds;               // same place and size as plantsInfo
            _gallery.ApplyScale(_scaler.Scale);        // and the same scale
            _gallery.SetPlant(_info.UserPlantId);

            _info.Visible = false;
            _gallery.Visible = true;
            _gallery.BringToFront();
        }
        private void HideGallery()
        {
            if (_gallery != null) _gallery.Visible = false;
            if (_info != null) { _info.Visible = true; _info.BringToFront(); }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && (_info is { Visible: true } || _gallery is { Visible: true }))
            {
                HidePlantInfo();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void OnWatered(int userPlantId)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(async () =>
            {
                try
                {
                    _rows = await UserPlantRepository.GetGrowingAsync();
                    var row = _rows.FirstOrDefault(r => r.UserPlantId == userPlantId);
                    if (row == null) return;

                    flpPlantslist.Controls.OfType<allPlantslayout>()
                        .FirstOrDefault(c => c.UserPlantId == userPlantId)?.SetPlant(row);
                }
                catch { }
            }));
        }
        private void HidePlantInfo()
        {
            if (_info != null) _info.Visible = false;
            if (_gallery != null) _gallery.Visible = false;
        }
    }
}