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
        public harvestReminderlayout()
        {
            InitializeComponent();
            plantName.AutoSize = false;
            plantName.AutoEllipsis = true;   // long names get "..." instead of overlapping the date
            Click += (s, e) => DayClicked?.Invoke(HarvestDay);
            Cursor = Cursors.Hand;
            HookClicks(this);
        }

        public int UserPlantId { get; private set; }
        public DateTime HarvestDay { get; private set; }
        public event Action<DateTime>? DayClicked;

        public void SetPlant(int userPlantId, string name, DateTime expectedHarvest)
        {
            HarvestDay = expectedHarvest.Date;
            UserPlantId = userPlantId;
            plantName.Text = CleanName(name);

            int days = (expectedHarvest.Date - DateTime.Today).Days;
            harvestDate.Text = days < 0 ? $"{-days}d overdue"
                             : days == 0 ? "Today"
                             : days == 1 ? "Tomorrow"
                             : $"In {days} days";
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
