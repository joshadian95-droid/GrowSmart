using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class harvestDaypopup : UserControl
    {
        public event Action<UserPlantRow>? ReadyRequested;
        public event Action<UserPlantRow>? NotYetRequested;
        public event Action<int>? TileDismissed;   // user plant id
        public harvestDaypopup()
        {
            InitializeComponent();
            plantsHarvestlist.WrapContents = true;     // tiles wrap onto the next row
            plantsHarvestlist.AutoScroll = true;
            plantsHarvestlist.Padding = new Padding(10, 10, 0, 0);   // left, top, right, bottom: shifts every tile
            
            CaptureDesign();
        }
        public harvestPlantstile? FindTile(int userPlantId) => plantsHarvestlist.Controls.OfType<harvestPlantstile>().FirstOrDefault(t => t.Row?.UserPlantId == userPlantId);
        private readonly Dictionary<Control, (Rectangle Bounds, Font Font)> _orig = new();
        private Size _origSize;
        private float _scale = 1f;

        // call once, right after InitializeComponent(), while the popup is at its designed size
        private void CaptureDesign()
        {
            _origSize = Size;
            Capture(this);
        }

        private void Capture(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                _orig[c] = (c.Bounds, c.Font);
                if (c == plantsHarvestlist) continue;   // tiles are created at runtime, handled below
                Capture(c);
            }
        }

        public void ApplyScale(float f)
        {
            if (_origSize.IsEmpty) return;
            _scale = f;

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

            foreach (var tile in plantsHarvestlist.Controls.OfType<harvestPlantstile>())
                CardScaler.Apply(tile, f);      // the helper from earlier scales a tile and its inner controls

            ResumeLayout(true);
        }
        public void SetDay(List<UserPlantRow> plants)
        {
            plantsHarvestlist.SuspendLayout();
            foreach (Control c in plantsHarvestlist.Controls.Cast<Control>().ToList())
            {
                plantsHarvestlist.Controls.Remove(c);
                c.Dispose();
            }

            foreach (var row in plants)
            {
                var tile = new harvestPlantstile();
                tile.SetPlant(row);
                tile.ReadyClicked += r => ReadyRequested?.Invoke(r);
                plantsHarvestlist.Controls.Add(tile);
                tile.NotYetClicked += t =>
                {
                    if (t.Row != null) NotYetRequested?.Invoke(t.Row);   // Form2 saves the new date, then removes the tile
                };

            }
            foreach (var tile in plantsHarvestlist.Controls.OfType<harvestPlantstile>())
                CardScaler.Apply(tile, _scale);

            plantsHarvestlist.ResumeLayout();
        }
        public void RemoveTile(int userPlantId)
        {
            var tile = plantsHarvestlist.Controls.OfType<harvestPlantstile>()
                   .FirstOrDefault(t => t.Row?.UserPlantId == userPlantId);
            if (tile == null) return;

            plantsHarvestlist.Controls.Remove(tile);
            tile.Dispose();

            if (plantsHarvestlist.Controls.Count == 0) Visible = false;   // nothing left to show
        }
    }
}
