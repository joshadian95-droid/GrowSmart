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
        public event Action? AlbumRequested;
        private readonly HashSet<Control> _albumControls = new();
        private bool _watering;
        private bool _removing;
        public bool IsAlbumControl(Control c) => _albumControls.Contains(c) || c == waterDay || c == removePlants;

        public plantsInfo()
        {
            InitializeComponent();
            MinimumSize = MaximumSize = Size;          // keep the designed size
            plantPicture.SizeMode = PictureBoxSizeMode.Zoom;
            WireAlbum();
            removePlants.Cursor = Cursors.Hand;
            removePlants.Click += async (s, e) => await RemoveAsync();
            waterDay.Cursor = Cursors.Hand;
            waterDay.Click += async (s, e) => await MarkWateredAsync();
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
        private async Task MarkWateredAsync()
        {
            if (_watering || UserPlantId == 0) return;     // ignore double clicks
            _watering = true;
            try
            {
                await UserPlantRepository.MarkWateredAsync(UserPlantId);
                waterDay.Text = "Watered today";           // the watered value
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not save the watering");
            }
            finally { _watering = false; }
        }
        private void WireAlbum()
        {
            _albumControls.Add(plantAlbum);                       // the icon

            foreach (var l in ControlTree.All(this).OfType<Label>()
                     .Where(l => l.Text.Trim().Equals("Album", StringComparison.OrdinalIgnoreCase)))
                _albumControls.Add(l);                            // the "Album" text next to it

            foreach (var c in _albumControls)
            {
                c.Cursor = Cursors.Hand;
                c.Click += (s, e) => AlbumRequested?.Invoke();
            }
        }

        private async Task RemoveAsync()
        {
            if (_removing || UserPlantId == 0) return;       // ignore double clicks

            var answer = MessageBox.Show(this,
                $"Do you want to delete {plantName.Text}?\n\nIt will be removed from your plants.",
                "Remove plant", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);            // "No" is the default, so Enter doesn't delete

            if (answer != DialogResult.Yes) return;

            _removing = true;
            try
            {
                await UserPlantRepository.RemovePlantAsync(UserPlantId);
                
                // ReloadAsync (called inside) refreshes every list and closes this popup
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not remove the plant");
            }
            finally { _removing = false; }
        }
    }
}
