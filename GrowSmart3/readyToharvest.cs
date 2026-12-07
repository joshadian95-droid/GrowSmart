using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class readyToharvest : UserControl
    {
        private int _count = 1;
        public UserPlantRow? Row { get; private set; }
        public event Action<UserPlantRow, int>? Confirmed;   // plant, number harvested
        public readyToharvest()
        {
            InitializeComponent();
            btnMinus.Click += (s, e) => SetCount(_count - 1);
            btnPlus.Click += (s, e) => SetCount(_count + 1);
            Disposed += (s, e) => plantPicture.Image?.Dispose();
            btnConfirm.Click += (s, e) => Confirm();

        }
        private readonly Dictionary<Control, (Rectangle Bounds, Font Font)> _orig = new();
        private Size _origSize;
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
            ResumeLayout(true);
        }
        public void SetPlant(UserPlantRow row)
        {
            Row = row;
            SetCount(1);
            _ = PlantPictures.ApplyAsync(plantPicture, row);   // letter first, then the real picture
        }

        private void SetCount(int n)
        {
            _count = Math.Max(1, n);
            lblCount.Text = _count.ToString();
        }
        private void button2_Click(object sender, EventArgs e) 
        { 

        }
        public void Confirm() { if (Row != null) Confirmed?.Invoke(Row, _count); }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
