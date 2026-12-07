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
            flpAllnotification.Resize += (s, e) => FitCards();
            CaptureDesign();
        }
        private readonly Dictionary<Control, (Rectangle Bounds, Font Font)> _orig = new();
        private Size _origSize;
        private void CaptureDesign()
        {
            _origSize = Size;
            Capture(this);
        }
        private void FitCards()
        {
            int bar = flpAllnotification.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
            int inner = flpAllnotification.ClientSize.Width - flpAllnotification.Padding.Horizontal - bar;

            flpAllnotification.SuspendLayout();
            foreach (Control card in flpAllnotification.Controls)
            {
                card.MinimumSize = card.MaximumSize = Size.Empty;
                card.Width = Math.Max(50, inner - card.Margin.Horizontal);
            }
            flpAllnotification.ResumeLayout(true);
        }
        private void Capture(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                _orig[c] = (c.Bounds, c.Font);
                if (c == flpAllnotification) continue;   // cards are created at runtime
                Capture(c);
            }
        }

        public void ApplyScale(float f)
        {
            if (_origSize.IsEmpty) return;

            SuspendLayout();
            Size = new Size((int)(_origSize.Width * f), (int)(_origSize.Height * f));

            foreach (var (c, o) in _orig)
            {
                c.Bounds = new Rectangle(
                    (int)(o.Bounds.X * f), (int)(o.Bounds.Y * f),
                    (int)(o.Bounds.Width * f), (int)(o.Bounds.Height * f));

                if (c is Label or Button)
                {
                    float size = Math.Max(6f, o.Font.Size * f);
                    if (Math.Abs(c.Font.Size - size) > 0.3f)
                    {
                        var old = c.Font;
                        c.Font = new Font(o.Font.FontFamily, size, o.Font.Style);
                        if (!ReferenceEquals(old, o.Font)) old.Dispose();
                    }
                }
            }

            // cards fill the list width, height scales
            foreach (Control card in flpAllnotification.Controls)
            {
                card.MinimumSize = card.MaximumSize = Size.Empty;
                card.Width = Math.Max(50, flpAllnotification.ClientSize.Width - card.Margin.Horizontal
                                          - SystemInformation.VerticalScrollBarWidth);
            }
            ResumeLayout(true);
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
            FitCards();
            label1.Text = due.Count == 0 ? "No reminders" : $"Reminders ({due.Count})";
        }
    }
}
