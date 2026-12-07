using System.Runtime.CompilerServices;

namespace GrowSmart3;

// Scales a card and all of its inner controls by a factor, always from the designed size
internal static class CardScaler
{
    private sealed class State
    {
        public Size Size;
        public Padding Margin;
        public Dictionary<Control, (Rectangle Bounds, Font Font)> Kids = new();
    }

    private static readonly ConditionalWeakTable<Control, State> States = new();

    public static void Apply(Control card, float f)
    {
        // the first call records the designed size, so call it before any scaling
        var st = States.GetValue(card, c =>
        {
            var s = new State { Size = c.Size, Margin = c.Margin };
            Capture(c, s);
            return s;
        });

        card.SuspendLayout();

        card.MinimumSize = card.MaximumSize = Size.Empty;
        card.Size = new Size((int)(st.Size.Width * f), (int)(st.Size.Height * f));
        card.MinimumSize = card.MaximumSize = card.Size;
        card.Margin = new Padding(
            (int)(st.Margin.Left * f), (int)(st.Margin.Top * f),
            (int)(st.Margin.Right * f), (int)(st.Margin.Bottom * f));

        foreach (var (c, o) in st.Kids)
        {
            var loc = new Point((int)(o.Bounds.X * f), (int)(o.Bounds.Y * f));
            if (c is Label { AutoSize: true })
                c.Location = loc;
            else
                c.Bounds = new Rectangle(loc,
                    new Size((int)(o.Bounds.Width * f), (int)(o.Bounds.Height * f)));

            if (c is Label or Button)
            {
                float size = Math.Max(6f, o.Font.Size * f);
                if (Math.Abs(c.Font.Size - size) > 0.3f)
                {
                    var old = c.Font;
                    c.Font = new Font(o.Font.FontFamily, size, o.Font.Style);
                    if (!ReferenceEquals(old, o.Font)) old.Dispose();   // only dispose fonts made here
                }
            }
        }

        card.ResumeLayout(true);
    }

    private static void Capture(Control parent, State s)
    {
        foreach (Control c in parent.Controls)
        {
            s.Kids[c] = (c.Bounds, c.Font);
            Capture(c, s);
        }
    }
}