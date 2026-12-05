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
    public partial class plantsInfo : UserControl
    {
        public int UserPlantId { get; private set; }
        public plantsInfo()
        {
            InitializeComponent();
            MinimumSize = MaximumSize = Size;          // keep the designed size
            plantPicture.SizeMode = PictureBoxSizeMode.Zoom;
            Disposed += (s, e) => plantPicture.Image?.Dispose();
        }
        public void SetPlant(UserPlantRow row)
        {
            UserPlantId = row.UserPlantId;

            plantName.Text = CleanName(row.CommonName);
            plantCategory.Text = PlantLabels.Category(row.Category);
            plantCondition.Text = row.IsHealthy ? "Healthy" : "Rotting";
            plantDate.Text = row.PlantingDate.ToString("MMM d, yyyy");
            harvestDate.Text = row.ExpectedHarvestDate.ToString("MMM d, yyyy");

            int days = (row.NextWaterDate.Date - DateTime.Today).Days;
            waterDay.Text = days < 0 ? $"Overdue {-days}d"
                          : days == 0 ? "Water today"
                          : days == 1 ? "Water tomorrow"
                          : $"Water in {days} days";

            plantPicture.Image?.Dispose();
            plantPicture.Image = PlantImageService.MakeInitialImage(row.DisplayName);
            _ = PlantPictures.ApplyAsync(plantPicture, row);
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
        public static async Task ApplyAsync(PictureBox box, PlantTypeItem plant)
        {
            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.Image?.Dispose();
            box.Image = PlantImageService.MakeInitialImage(plant.CommonName);

            var img = await PlantImageService.GetImageAsync(plant);
            if (img == null) return;
            if (box.IsDisposed) { img.Dispose(); return; }

            var old = box.Image;
            box.Image = img;
            old?.Dispose();
        }
    }
}
