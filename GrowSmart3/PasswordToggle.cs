using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GrowSmart3
{
    internal static class PasswordToggle
    {
        // Clicking the picture box switches the textbox between hidden and visible text.
        // shownImage / hiddenImage are optional: pass your own icons, or leave them out to use drawn ones.
        public static void Attach(TextBox box, PictureBox pic, Image? shownImage = null, Image? hiddenImage = null)
        {
            Color ink = Color.FromArgb(45, 69, 47);
            Image shown = shownImage ?? DrawEye(false, ink);
            Image hidden = hiddenImage ?? DrawEye(true, ink);
            bool visible = false;

            void Apply()
            {
                box.PasswordChar = '\0';                  // a designer PasswordChar would keep masking
                box.UseSystemPasswordChar = !visible;
                pic.Image = visible ? shown : hidden;
            }

            // sit at the right end of the textbox (only when both share the same parent)
            if (pic.Parent == box.Parent)
            {
                int size = Math.Max(16, box.Height - 8);
                pic.Size = new Size(size, size);
                pic.Location = new Point(box.Right - size - 4, box.Top + (box.Height - size) / 2);
                pic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                pic.BringToFront();                       // a picture box under the textbox can't be clicked
            }

            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = box.BackColor;
            pic.Cursor = Cursors.Hand;

            pic.Click += (s, e) =>
            {
                visible = !visible;
                Apply();
                box.Focus();
                box.SelectionStart = box.TextLength;      // keep the caret at the end
            };

            pic.Disposed += (s, e) =>
            {
                if (shownImage == null) shown.Dispose();
                if (hiddenImage == null) hidden.Dispose();
            };

            Apply();
        }

        private static Bitmap DrawEye(bool slashed, Color color, int size = 48)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var pen = new Pen(color, size / 12f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var path = new GraphicsPath();
            path.AddBezier(size * 0.06f, size * 0.5f, size * 0.30f, size * 0.18f,
                           size * 0.70f, size * 0.18f, size * 0.94f, size * 0.5f);
            path.AddBezier(size * 0.94f, size * 0.5f, size * 0.70f, size * 0.82f,
                           size * 0.30f, size * 0.82f, size * 0.06f, size * 0.5f);
            g.DrawPath(pen, path);

            using var brush = new SolidBrush(color);
            float r = size * 0.14f;
            g.FillEllipse(brush, size / 2f - r, size / 2f - r, r * 2, r * 2);

            if (slashed)
                g.DrawLine(pen, size * 0.16f, size * 0.84f, size * 0.84f, size * 0.16f);

            return bmp;
        }
    }
}