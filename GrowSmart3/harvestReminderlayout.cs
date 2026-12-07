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
    public partial class harvestReminderlayout : UserControl
    {
        private int _padRight;   // day label to the card's right edge
        private int _nameGap;    // space between name and day label

        public int UserPlantId { get; private set; }
        public DateTime HarvestDay { get; private set; }
        public event Action<DateTime>? DayClicked;

        public harvestReminderlayout()
        {
            InitializeComponent();
            // spacing measured from your design, so it looks the same at any width
            _padRight = ClientSize.Width - harvestDate.Right;
            _nameGap = harvestDate.Left - plantName.Right;

            // single line with "..." instead of wrapping
            plantName.AutoSize = false;
            plantName.AutoEllipsis = true;
            harvestDate.AutoSize = true;

            Click += (s, e) => DayClicked?.Invoke(HarvestDay);
            Cursor = Cursors.Hand;
            HookClicks(this);

            Resize += (s, e) => LayoutParts();
            LayoutParts();
        }

        private void LayoutParts()
        {
            harvestDate.Left = ClientSize.Width - _padRight - harvestDate.Width;
            plantName.Width = Math.Max(20, harvestDate.Left - _nameGap - plantName.Left);

            // keep both text lines vertically centered in the card
            harvestDate.Top = (ClientSize.Height - harvestDate.Height) / 2;
            plantName.Height = Math.Min(plantName.Height, ClientSize.Height - 4);
            plantName.Top = (ClientSize.Height - plantName.Height) / 2;
        }

        public void SetPlant(int userPlantId, string name, DateTime expectedHarvest)
        {
            UserPlantId = userPlantId;
            HarvestDay = expectedHarvest.Date;
            plantName.Text = CleanName(name);

            int days = (expectedHarvest.Date - DateTime.Today).Days;
            harvestDate.Text = days < 0 ? $"{-days}d overdue"
                             : days == 0 ? "Today"
                             : days == 1 ? "Tomorrow"
                             : $"In {days} days";

            LayoutParts();   // the text width changed
        }
        private static string CleanName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            string text = Regex.Replace(name, @"\s*\([^)]*\)", "");
            int open = text.IndexOf('(');
            if (open >= 0) text = text[..open];
            var kept = text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                           .Where(w => !w.Any(char.IsDigit)).ToArray();
            string result = kept.Length > 0 ? string.Join(' ', kept) : text.Trim();
            return result.Trim();
        }
        private void HookClicks(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.Click += (s, e) => DayClicked?.Invoke(HarvestDay);
                c.Cursor = Cursors.Hand;
                HookClicks(c);
            }
        }
        private void harvestReminderlayout_Load(object sender, EventArgs e)
        {

        }
    }
}
