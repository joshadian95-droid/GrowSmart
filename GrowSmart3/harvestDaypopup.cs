using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class harvestDaypopup : UserControl
    {
        public harvestDaypopup()
        {
            InitializeComponent();
            plantsHarvestlist.WrapContents = true;     // tiles wrap onto the next row
            plantsHarvestlist.AutoScroll = true;
            plantsHarvestlist.Padding = new Padding(10, 10, 0, 0);   // left, top, right, bottom: shifts every tile
        }
        public void SetDay(List<UserPlantRow> plants)
        {
            plantsHarvestlist.SuspendLayout();
            foreach (Control c in plantsHarvestlist.Controls.Cast<Control>().ToList())
            {
                plantsHarvestlist.Controls.Remove(c);
                c.Dispose();
            }

            foreach (var row in plants)
            {
                var tile = new harvestPlantstile();
                tile.SetPlant(row);
                plantsHarvestlist.Controls.Add(tile);
            }
            plantsHarvestlist.ResumeLayout();
        }
    }
}
