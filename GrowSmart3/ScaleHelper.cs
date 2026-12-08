using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GrowSmart3
{
    /// Captures a control's design-time layout once, then scales it to any size
    /// (same idea as Form2.ScaleDashboard).
    internal sealed class ScaleHelper
    {
        private readonly Control _root;
        private readonly Dictionary<Control, (Rectangle Bounds, Font Font)> _orig = new();

        public Size OriginalSize { get; }
        public float FX { get; private set; } = 1f;
        public float FY { get; private set; } = 1f;
        public float Scale { get; private set; } = 1f;     // used for fonts and cards

        public ScaleHelper(Control root)
        {
            _root = root;
            OriginalSize = root.ClientSize;
            Capture(root);
        }

        private void Capture(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                _orig[c] = (c.Bounds, c.Font);

                // we place everything ourselves, so docking/anchoring must not interfere
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                // children of these are created at runtime or scaled elsewhere
                if (c is FlowLayoutPanel or MonthCalendar or UserControl) continue;
                Capture(c);
            }
        }

        /// Scales to a target client size. Returns true if the font scale changed.
        public bool Apply(Size target)
        {
            if (OriginalSize.Width == 0 || OriginalSize.Height == 0 ||
                target.Width == 0 || target.Height == 0) return false;

            return Apply((float)target.Width / OriginalSize.Width,
                         (float)target.Height / OriginalSize.Height);
        }
        public bool Apply(float fx, float fy)
        {
            FX = fx;
            FY = fy;
            float f = Math.Min(fx, fy);
            bool changed = Math.Abs(f - Scale) > 0.01f;
            Scale = f;

            _root.SuspendLayout();
            foreach (var (c, o) in _orig)
            {
                var loc = new Point((int)(o.Bounds.X * FX), (int)(o.Bounds.Y * FY));

                if (c is MonthCalendar || c is Label { AutoSize: true })
                    c.Location = loc;                       // these size themselves
                else
                    c.Bounds = new Rectangle(loc,
                        new Size((int)(o.Bounds.Width * FX), (int)(o.Bounds.Height * FY)));
                if (c is Label or Button or TextBoxBase or CheckBox)
                    if (c is Label or Button)
                {
                    float size = Math.Max(6f, o.Font.Size * f);
                    if (Math.Abs(c.Font.Size - size) > 0.5f)
                    {
                        var old = c.Font;
                        c.Font = new Font(o.Font.FontFamily, size, o.Font.Style);
                        if (!ReferenceEquals(old, o.Font)) old.Dispose();
                    }
                }
            }
            _root.ResumeLayout(false);
            return changed;
        }

        /// For popups: keep the original proportions and just grow/shrink by a factor.
        public void ApplyUniform(float scale)
        {
            var size = new Size((int)(OriginalSize.Width * scale), (int)(OriginalSize.Height * scale));
            _root.ClientSize = size;
            Apply(size);
        }
    }
}