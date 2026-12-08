using System;
using System.Drawing;
using System.Windows.Forms;

namespace GrowSmart3
{
    internal static class FontScale
    {
        public static void Apply(Control c, Font baseFont, float f)
        {
            float size = Math.Max(6f, baseFont.Size * f);
            if (Math.Abs(c.Font.Size - size) < 0.3f) return;

            var old = c.Font;
            c.Font = new Font(baseFont.FontFamily, size, baseFont.Style);
            if (!ReferenceEquals(old, baseFont)) old.Dispose();   // only dispose fonts made here
        }
    }
}