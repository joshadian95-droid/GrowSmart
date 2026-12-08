using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class allPlantslayout : UserControl
    {
        public int UserPlantId { get; private set; }
        public UserPlantRow? Row { get; private set; }
        public event Action<UserPlantRow>? PlantClicked;
        public allPlantslayout()
        {
            InitializeComponent();
            AutoSize = false;
            Dock = DockStyle.None;
            Anchor = AnchorStyles.Top | AnchorStyles.Left;
            MinimumSize = MaximumSize = Size;
            plantName.AutoEllipsis = true;
            plantLocation.AutoEllipsis = true;
            plantLocation.AutoEllipsis = true;
            Disposed += (s, e) => plantPicture.Image?.Dispose();
            Click += (s, e) => { if (Row != null) PlantClicked?.Invoke(Row); };
            Cursor = Cursors.Hand;
            HookClicks(this);
        }
        public void SetPlant(UserPlantRow row)
        {
            Row = row;
            UserPlantId = row.UserPlantId;
            _ = PlantPictures.ApplyAsync(plantPicture, row);
            plantName.Text = CleanName(row.DisplayName);
            plantCategory.Text = PlantLabels.Category(row.Category);   // your existing helper
            plantLocation.Text = row.Location;
            SetCondition(row.IsHealthy);

            int days = (row.NextWaterDate.Date - DateTime.Today).Days;
            waterDay.Text = days < 0 ? $"Overdue {-days}d"
                          : days == 0 ? "Water today"
                          : days == 1 ? "Water tomorrow"
                          : $"Water in {days} days";
            _ = LoadPictureAsync(row);
        }
        private async Task LoadPictureAsync(UserPlantRow row)
        {
            plantPicture.SizeMode = PictureBoxSizeMode.Zoom;
            plantPicture.Image?.Dispose();
            plantPicture.Image = PlantImageService.MakeInitialImage(row.DisplayName);

            if (row.UserPlantId <= 0) return;

            var img = await PlantImageService.GetImageAsync(row.UserPlantId, row.CommonName);
            if (img == null) return;
            if (IsDisposed) { img.Dispose(); return; }

            var old = plantPicture.Image;
            plantPicture.Image = img;
            old?.Dispose();
        }
        private static string CleanName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";

            string text = Regex.Replace(name, @"\s*\([^)]*\)", "");

            int open = text.IndexOf('(');
            if (open >= 0) text = text[..open];

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var kept = words.Where(w => !w.Any(char.IsDigit)).ToArray();

            string result = kept.Length > 0 ? string.Join(' ', kept) : text.Trim();
            return result.Trim();
        }
        public void SetCondition(bool isHealthy)
        {
            plantCondition.Text = isHealthy ? "Healthy" : "Rotting";
            plantCondition.ForeColor = isHealthy ? Color.FromArgb(17, 130, 55) : Color.FromArgb(98, 53, 1);
        }
        private void allPlantslayout_Load(object sender, EventArgs e)
        {

        }
        private void HookClicks(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.Click += (s, e) => { if (Row != null) PlantClicked?.Invoke(Row); };
                c.Cursor = Cursors.Hand;
                HookClicks(c);
            }
        }
    }
}
