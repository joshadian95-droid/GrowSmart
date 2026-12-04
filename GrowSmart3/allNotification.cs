using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class allNotification : UserControl
    {
        public allNotification()
        {
            InitializeComponent();
            flpAllnotification.FlowDirection = FlowDirection.TopDown;
            flpAllnotification.WrapContents = false;
            flpAllnotification.AutoScroll = true;
        }
        public void SetReminders(List<UserPlantRow> rows)
        {
            var due = rows.Where(r => r.NextWaterDate.Date <= DateTime.Today)
                          .OrderBy(r => r.NextWaterDate)
                          .ToList();

            flpAllnotification.SuspendLayout();
            foreach (Control c in flpAllnotification.Controls.Cast<Control>().ToList())
            {
                flpAllnotification.Controls.Remove(c);
                c.Dispose();
            }

            foreach (var row in due)
            {
                var card = new popupNotiflayout();
                bool overdue = row.NextWaterDate.Date < DateTime.Today;
                card.SetPlant(row.DisplayName, overdue ? "Overdue for water" : "Need water");
                flpAllnotification.Controls.Add(card);
            }
            flpAllnotification.ResumeLayout();

            label1.Text = due.Count == 0 ? "No reminders" : $"Reminders ({due.Count})";
        }
    }
}
