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
    public partial class harvestPlantstile : UserControl
    {
        public UserPlantRow? Row { get; private set; }
        public event Action<UserPlantRow>? ReadyClicked;
        public event Action<UserPlantRow>? ReadyRequested;
        public event Action<harvestPlantstile>? NotYetClicked;
        public harvestPlantstile()
        {
            InitializeComponent();
            plantName.AutoEllipsis = true;
            plantLocation.AutoEllipsis = true;
            Disposed += (s, e) => pictureBox1.Image?.Dispose();
            btnReady.Click += (s, e) => { if (Row != null) ReadyClicked?.Invoke(Row); };
            btnNotyet.Click += (s, e) => NotYetClicked?.Invoke(this);
        }
        public void SetPlant(UserPlantRow row)
        {
            Row = row;
            plantName.Text = CleanName(row.CommonName);
            plantLocation.Text = row.Location;
            _ = PlantPictures.ApplyAsync(pictureBox1, row);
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

    }
}
