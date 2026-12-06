using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class harvestLogs : UserControl
    {
        public harvestLogs()
        {
            InitializeComponent();
            plantsHarvestlist.FlowDirection = FlowDirection.TopDown;
            plantsHarvestlist.WrapContents = true;
            plantsHarvestlist.AutoScroll = true;

            UserPlantRepository.HarvestsChanged += OnHarvestsChanged;
            Disposed += (s, e) => UserPlantRepository.HarvestsChanged -= OnHarvestsChanged;
        }
        private void OnHarvestsChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(async () => await LoadAsync()));
        }

        public async Task LoadAsync()
        {
            try
            {
                var logs = await UserPlantRepository.GetHarvestsAsync();

                plantsHarvestlist.SuspendLayout();
                foreach (Control c in plantsHarvestlist.Controls.Cast<Control>().ToList())
                {
                    plantsHarvestlist.Controls.Remove(c);
                    c.Dispose();
                }

                foreach (var h in logs)
                {
                    var tile = new harvestedPlantstile();
                    tile.SetHarvest(h);
                    plantsHarvestlist.Controls.Add(tile);
                }
                plantsHarvestlist.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not load harvests");
            }
        }
    }
}
