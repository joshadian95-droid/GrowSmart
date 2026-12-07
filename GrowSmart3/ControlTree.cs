using System.Collections.Generic;
using System.Windows.Forms;

namespace GrowSmart3
{
    internal static class ControlTree
    {
        public static IEnumerable<Control> All(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var d in All(c)) yield return d;
            }
        }
    }
}
