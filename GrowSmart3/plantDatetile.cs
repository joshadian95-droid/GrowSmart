using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class plantDatetile : UserControl
    {
        private readonly ToolTip _toolTip = new ToolTip();
        private readonly Color _defaultBackColor;
           // harvest-day highlight
        private string? _plantKey;                                                     // which plants are shown now

        public DateTime Date { get; private set; }
        public event Action<DateTime>? DayClicked;

        public plantDatetile()
        {
            InitializeComponent();
            DoubleBuffered = true;
            _defaultBackColor = BackColor;               // remember the normal color

            plantPicture.SizeMode = PictureBoxSizeMode.Zoom;
            plantPicture.BackColor = Color.Transparent;
            plantPicture.Visible = false;                // only shown on harvest days
            lblDay.BackColor = Color.Transparent;

            Click += (s, e) => DayClicked?.Invoke(Date);
            lblDay.Click += (s, e) => DayClicked?.Invoke(Date);
            plantPicture.Click += (s, e) => DayClicked?.Invoke(Date);

            Resize += (s, e) => LayoutInner();
            LayoutInner();

            Disposed += (s, e) =>
            {
                plantPicture.Image?.Dispose();   // remove this line if PlantPictures caches images
                _toolTip.Dispose();
            };
        }

        // day number at the top-left, picture fills the rest of the tile
        private void LayoutInner()
        {
            lblDay.AutoSize = false;
            lblDay.TextAlign = ContentAlignment.MiddleCenter;
            lblDay.SetBounds(0, 2, Width, lblDay.Font.Height + 6);   // full tile width, so the number is centered

            int top = lblDay.Bottom;
            plantPicture.SetBounds(2, top,
                Math.Max(0, Width - 4),
                Math.Max(0, Height - top - 2));
        }

        public void SetDay(DateTime date, bool inMonth)
        {
            Date = date.Date;
            lblDay.Text = date.Day.ToString();
            lblDay.ForeColor = inMonth ? Color.White : Color.FromArgb(150, 185, 165);
        }

        public void SetPlants(List<UserPlantRow> plants)
        {
            string key = string.Join(",", plants.Select(p => p.UserPlantId));
            if (key == _plantKey) return;                // same plants as before: skip the work
            _plantKey = key;

            if (plants.Count == 0)
            {
                plantPicture.Visible = false;
                BackColor = _defaultBackColor;
                _toolTip.SetToolTip(plantPicture, null);
                return;
            }

            plantPicture.Visible = true;
            _ = PlantPictures.ApplyAsync(plantPicture, plants[0]);
            _toolTip.SetToolTip(plantPicture, string.Join(", ", plants.Select(p => p.DisplayName)));
        }
    }
}