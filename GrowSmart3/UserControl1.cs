using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class userGallerytile : UserControl
    {
        public string FilePath { get; private set; } = "";
        public event Action<userGallerytile>? PhotoClicked;

        private Font _dateBase = null!;                 // the designed date font
        private float _fontScale = 1f;
        private Color _normalBack;
        private Color _normalFore;
        private static readonly Color SelectedBack = Color.FromArgb(46, 125, 80);

        public userGallerytile()
        {
            InitializeComponent();
            DoubleBuffered = true;

            _dateBase = saveDate.Font;
            _normalBack = BackColor;
            _normalFore = saveDate.ForeColor;

            userNewpicture.SizeMode = PictureBoxSizeMode.Zoom;
            saveDate.AutoSize = false;
            saveDate.AutoEllipsis = false;
            saveDate.UseMnemonic = false;
            saveDate.TextAlign = ContentAlignment.MiddleCenter;
            saveDate.BackColor = Color.Transparent;

            Cursor = userNewpicture.Cursor = saveDate.Cursor = Cursors.Hand;
            Click += (s, e) => PhotoClicked?.Invoke(this);
            userNewpicture.Click += (s, e) => PhotoClicked?.Invoke(this);
            saveDate.Click += (s, e) => PhotoClicked?.Invoke(this);

            Resize += (s, e) => LayoutInner();
            Disposed += (s, e) => userNewpicture.Image?.Dispose();
            LayoutInner();
        }

        public void SetPhoto(string path, Image thumbnail, DateTime date)
        {
            FilePath = path;
            userNewpicture.Image?.Dispose();
            userNewpicture.Image = thumbnail;
            saveDate.Text = date.ToString("MMM d, yyyy");
            LayoutInner();
        }

        public void SetSelected(bool on)
        {
            BackColor = on ? SelectedBack : _normalBack;
            saveDate.ForeColor = on ? Color.White : _normalFore;
        }

        public void ApplyFontScale(float f)
        {
            _fontScale = f;
            LayoutInner();
        }

        // the height this tile needs for a given width: a square picture plus the date line
        public int HeightForWidth(int w) => (w - 4) + FontHeight() + 10;

        private int FontHeight() => saveDate.Font.Height + 6;

        // shrinks the date font until the whole date fits on one line
        private void FitDate()
        {
            float size = Math.Max(6f, _dateBase.Size * _fontScale);
            int avail = Math.Max(10, Width - 4);

            while (size > 6f)
            {
                using var test = new Font(_dateBase.FontFamily, size, _dateBase.Style);
                if (TextRenderer.MeasureText(saveDate.Text, test).Width <= avail) break;
                size -= 0.5f;
            }

            if (Math.Abs(saveDate.Font.Size - size) > 0.2f)
            {
                var old = saveDate.Font;
                saveDate.Font = new Font(_dateBase.FontFamily, size, _dateBase.Style);
                if (!ReferenceEquals(old, _dateBase)) old.Dispose();
            }
        }

        // picture fills the tile, the date sits under it
        private void LayoutInner()
        {
            FitDate();
            int h = FontHeight();
            saveDate.SetBounds(0, Math.Max(0, Height - h), Width, h);
            userNewpicture.SetBounds(2, 2, Math.Max(0, Width - 4), Math.Max(0, Height - h - 4));
        }
    }
}
