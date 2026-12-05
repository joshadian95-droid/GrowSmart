using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{

    public partial class myPlantssection : UserControl
    {
        public myPlantssection()
        {
            InitializeComponent();
            flpPlantslist.FlowDirection = FlowDirection.TopDown;
            flpPlantslist.WrapContents = false;
            flpPlantslist.AutoScroll = true;

            Load += async (s, e) => await LoadAsync();
            // keep the list current when a plant is added
            UserPlantRepository.PlantsLoaded += OnPlantsLoaded;
            Disposed += (s, e) => UserPlantRepository.PlantsLoaded -= OnPlantsLoaded;
            UserPlantRepository.HealthChanged += OnHealthChanged;
            Disposed += (s, e) => UserPlantRepository.HealthChanged -= OnHealthChanged;
            btnPlantcategories.Click += (s, e) => TogglePopup();
            Click += (s, e) => { if (_categoryPopup != null) _categoryPopup.Visible = false; };
            flpPlantslist.Click += (s, e) => { if (_categoryPopup != null) _categoryPopup.Visible = false; };
        }
        private plantsInfo? _info;
        private bool _infoAnimating;
        private List<UserPlantRow> _rows = new();
        private plantsCategorylist? _categoryPopup;
        private string _filter = "All";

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
                _categoryPopup.CategorySelected += key =>
                {
                    _filter = key;
                    ApplyFilter();
                    _categoryPopup.Visible = false;     // close after choosing
                };
                Controls.Add(_categoryPopup);
            }

            if (_categoryPopup.Visible) { _categoryPopup.Visible = false; return; }

            _categoryPopup.SetData(_rows);

            // place it just under the button, whatever the button's parent is
            Point p = PointToClient(btnPlantcategories.Parent!.PointToScreen(
                new Point(btnPlantcategories.Left, btnPlantcategories.Bottom + 4)));
            _categoryPopup.Location = p;
            _categoryPopup.Visible = true;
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

            lbPlantscategory.Text = _filter == "All" ? "All Plants": plantsCategorylist.TitleFor(_filter);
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
            ApplyFilter();                                            // keeps the selected category
            if (_categoryPopup is { Visible: true }) _categoryPopup.SetData(rows);
        }
        private async void ShowPlantInfo(UserPlantRow row)
        {
            if (_infoAnimating) return;

            if (_info == null)
            {
                _info = new plantsInfo { Visible = false };
                _info.Click += (s, e) => HidePlantInfo();           // click the popup to close
                foreach (Control c in _info.Controls) c.Click += (s, e) => HidePlantInfo();
                Controls.Add(_info);
            }

            _info.SetPlant(row);

            int x = 410;
            int y = 90;

            _infoAnimating = true;
            _info.Location = new Point(x, ClientSize.Height);        // start below the section
            _info.Visible = true;
            _info.BringToFront();

            int from = _info.Top;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < 250)
            {
                double t = sw.ElapsedMilliseconds / 250.0;
                _info.Top = from + (int)((y - from) * (1 - Math.Pow(1 - t, 3)));
                await Task.Delay(10);
            }
            _info.Top = y;
            _infoAnimating = false;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && _info is { Visible: true })
            {
                HidePlantInfo();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void HidePlantInfo()
        {
            if (_info != null) _info.Visible = false;
        }
    }
}
