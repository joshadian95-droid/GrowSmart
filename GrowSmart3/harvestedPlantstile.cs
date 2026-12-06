using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class harvestedPlantstile : UserControl
    {
        public harvestedPlantstile()
        {
            InitializeComponent();
        }
        public void SetHarvest(HarvestRecord h)
        {
            plantName.Text = h.PlantName;
            harvestDate.Text = h.HarvestDate.ToString("MMM d, yyyy");
            harvestedQuantity.Text = "x" + h.Quantity;
            _ = PlantPictures.ApplyAsync(plantPicture, h.PlantTypeId, h.PlantName);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            plantName.AutoEllipsis = true;
            Disposed += (s, e) => plantPicture.Image?.Dispose();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
