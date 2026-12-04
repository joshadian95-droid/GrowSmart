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
    }
}
