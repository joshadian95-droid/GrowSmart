using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3

{

    public partial class Form2 : Form
    {
        private Image backgroundImage;

        public Form2()
        {
            InitializeComponent();

            backgroundImage = dashBoardPanel.BackgroundImage;
            dashBoardPanel.BackgroundImage = SetOpacity(backgroundImage, 0.4f);
            flpMyplants.FlowDirection = FlowDirection.TopDown;
            flpMyplants.WrapContents = false;
            Load += async (s, e) => await LoadMyPlantsAsync();
            // turn off horizontal scrolling, keep vertical
            flpMyplants.HorizontalScroll.Enabled = false;
            flpMyplants.HorizontalScroll.Visible = false;
            flpMyplants.HorizontalScroll.Maximum = 0;
            flpMyplants.AutoScroll = true;

        }
        private List<UserPlantRow> _rows = new();
        private static readonly Color NavNormal = Color.FromArgb(45, 69, 47);
        private static readonly Color NavActive = Color.FromArgb(202, 219, 183);
        private addPlantspopup? _addPlantsView;
        private plantsView? _plantsView;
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

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ShowSection(Panel selected, Button activtButton)
        {
            //dashBoardPanel.Visible = selected == dashBoardPanel;
            //myPlantpanel.Visible = selected == myPlantpanel;
            //harvestLogPanel.Visible = selected == harvestLogPanel;

            foreach (Control c in flowLayoutPanel1.Controls)
            {
                if (c is Button b)
                {
                    bool active = b == activtButton;
                    b.BackColor = active ? NavActive : NavNormal;
                    b.ForeColor = active ? NavActive : Color.White;
                }
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowSection(dashBoardPanel, btnDashboard);
        }

        private void btnMyplants_Click(object sender, EventArgs e)
        {
            //ShowSection(myPlantpanel, btnMyplants);
        }

        private void btnHarvestlog_Click(object sender, EventArgs e)
        {
            //ShowSection(harvestLogPanel, btnHarvestlog);
        }

        private void btnNewPlant_Click(object sender, EventArgs e)
        {
            ShowAddPlants();
        }
        private void ShowAddPlants()
        {
            if (_addPlantsView == null)
            {
                _addPlantsView = new addPlantspopup { };
                _addPlantsView.Location = new Point(160, 20);
                _addPlantsView.PlantSelected += ShowPlantsView;
                this.Controls.Add(_addPlantsView);
            }

            _addPlantsView.Show();
            _addPlantsView.BringToFront();   // this is what makes it visible
        }
        private void ShowPlantsView(PlantTypeItem plant)
        {
            int gap = 12;
            int left = 20;
            int top = 20;

            if (_plantsView == null)
            {
                _plantsView = new plantsView { Location = new Point(160, 20) };
                this.Controls.Add(_plantsView);
            }

            if (_addPlantsView != null && _addPlantsView.Visible)
            {
                left = _addPlantsView.Right + gap;   // directly to the right of the list
                top = _addPlantsView.Top;            // same top edge as the list
            }

            _plantsView.Location = new Point(left, top);
            _plantsView.SetPlant(plant);   // see below

            _plantsView.Show();
            _plantsView.BringToFront();

            _plantsView.PlantSaved += async () =>
            {
                _addPlantsView.Hide();
                _plantsView.Hide();
                await AddNewestPlantRowAsync();
            };
        }

        private void flpMyplants_Paint(object sender, PaintEventArgs e)
        {

        }
        private async Task AddNewestPlantRowAsync()
        {
            var rows = await UserPlantRepository.GetGrowingAsync();
            if (rows.Count == 0) return;

            var newest = rows[0];
            if (flpMyplants.Controls.OfType<plantsListlayout>().Any(c => c.UserPlantId == newest.UserPlantId))
                return;   // already shown

            _plantsView.PlantSaved += async () =>
            {
                _plantsView.Hide();
                await LoadMyPlantsAsync();
            };

            var item = new plantsListlayout();
            item.SetPlant(newest);
            flpMyplants.Controls.Add(item);
            flpMyplants.Controls.SetChildIndex(item, 0);
        }
        private async Task LoadMyPlantsAsync()
        {
            try
            {
                var rows = await UserPlantRepository.GetGrowingAsync();
                _rows = rows;
                monthCalendar1.BoldedDates = rows.Select(r => r.ExpectedHarvestDate.Date).Distinct().ToArray();
                monthCalendar1.UpdateBoldedDates();
                flpMyplants.SuspendLayout();
                foreach (Control c in flpMyplants.Controls.Cast<Control>().ToList())
                {
                    flpMyplants.Controls.Remove(c);
                    c.Dispose();
                }

                // GetGrowingAsync returns newest first, so add in that order
                foreach (var row in rows)
                {
                    var item = new plantsListlayout();
                    item.SetPlant(row);
                    flpMyplants.Controls.Add(item);
                }
                flpMyplants.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not load My Plants");
            }
        }
    }
}
