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
    public partial class plantsListlayout : UserControl
    {
        public int UserPlantId { get; private set; }
        public plantsListlayout()
        {
            InitializeComponent();
            picturePlant.SizeMode = PictureBoxSizeMode.Zoom;
            Disposed += (s, e) => picturePlant.Image?.Dispose();
        }

        public void SetPlant(UserPlantRow row)
        {
            string commonName = CleanName(row.DisplayName);
            UserPlantId = row.UserPlantId;               // check names in PlantModels.cs
            _ = PlantPictures.ApplyAsync(picturePlant, row);
            plantName.Text = commonName;
            plantingMode.Text = row.Location;            // "Pot" or "Plot 1"
            plantCategory.Text = string.IsNullOrWhiteSpace(row.Category) ? "" : char.ToUpper(row.Category[0]) + row.Category[1..];

            int days = (row.NextWaterDate.Date - DateTime.Today).Days;
            waterDay.Text = days <= 0 ? "today" : days == 1 ? "1 day" : $"{days} days";

            _ = LoadPictureAsync(row);
        }

        private static string CleanName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";

            // 1. Remove anything inside parentheses, including the brackets
            string text = Regex.Replace(name, @"\s*\([^)]*\)", "");

            // 2. Remove an unclosed bracket and everything after it, e.g. "Tomato (Solanum"
            int open = text.IndexOf('(');
            if (open >= 0) text = text[..open];

            // 3. Drop leading code words that contain digits, e.g. "0900" or "119-40B"
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var kept = words.Where(w => !w.Any(char.IsDigit)).ToArray();

            string result = kept.Length > 0 ? string.Join(' ', kept) : text.Trim();
            return result.Trim();
        }
        private async Task LoadPictureAsync(UserPlantRow row)
        {
            picturePlant.SizeMode = PictureBoxSizeMode.Zoom;
            picturePlant.Image?.Dispose();
            picturePlant.Image = PlantImageService.MakeInitialImage(row.DisplayName);

            if (row.PlantTypeId <= 0) return;

            var img = await PlantImageService.GetImageAsync(row.PlantTypeId, row.CommonName);
            if (img == null) return;
            if (IsDisposed) { img.Dispose(); return; }

            var old = picturePlant.Image;
            picturePlant.Image = img;
            old?.Dispose();
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
