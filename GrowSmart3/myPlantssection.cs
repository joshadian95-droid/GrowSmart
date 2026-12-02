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
            UserPlantRepository.PlantsChanged += OnPlantsChanged;
            Disposed += (s, e) => UserPlantRepository.PlantsChanged -= OnPlantsChanged;
        }
        private void OnPlantsChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(async () => await LoadAsync()));
        }

        public async Task LoadAsync()
        {
            try
            {
                var rows = await UserPlantRepository.GetGrowingAsync();

                flpPlantslist.SuspendLayout();
                foreach (Control c in flpPlantslist.Controls.Cast<Control>().ToList())
                {
                    flpPlantslist.Controls.Remove(c);
                    c.Dispose();
                }

                foreach (var row in rows)
                {
                    var card = new allPlantslayout();
                    card.SetPlant(row);
                    flpPlantslist.Controls.Add(card);
                }
                flpPlantslist.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not load plants");
            }
        }
    }
}
