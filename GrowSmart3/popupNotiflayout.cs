using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class popupNotiflayout : UserControl
    {
        public popupNotiflayout()
        {
            InitializeComponent();
            MinimumSize = MaximumSize = Size;        // keep the size you designed
            plantName.AutoEllipsis = true;
        }
        public void SetPlant(string name, string message)
        {
            plantName.Text = CleanName(name);
            lblMessage.Text = message;
        }
        private static string CleanName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";

            // 1. Remove anything inside parentheses, including the brackets
            string text = Regex.Replace(name, @"\s*\([^)]*\)", "");

            // 2. Remove an unclosed bracket and everything after it, e.g. "Tomato (Solanum"
            int open = text.IndexOf('(');
            if (open >= 0) text = text[..open];

            // 3. Drop leading code words that contain digits, e.g. "0900" or "119-40B"
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var kept = words.Where(w => !w.Any(char.IsDigit)).ToArray();

            string result = kept.Length > 0 ? string.Join(' ', kept) : text.Trim();
            return result.Trim();
        }
    }
}
