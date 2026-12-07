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
        private int _padRight;   // message label to the card's right edge
        private int _nameGap;    // space between name and message

        public popupNotiflayout()
        {
            InitializeComponent();
            _padRight = ClientSize.Width - lblMessage.Right;
            _nameGap = lblMessage.Left - plantName.Right;

            plantName.AutoSize = false;
            plantName.AutoEllipsis = true;
            lblMessage.AutoSize = true;

            Resize += (s, e) => LayoutParts();
            LayoutParts();
        }
        private void LayoutParts()
        {
            lblMessage.Left = ClientSize.Width - _padRight - lblMessage.Width;
            lblMessage.Top = (ClientSize.Height - lblMessage.Height) / 2;

            plantName.Width = Math.Max(20, lblMessage.Left - _nameGap - plantName.Left);
            plantName.Top = (ClientSize.Height - plantName.Height) / 2;
        }
        public void SetPlant(string name, string message)
        {
            plantName.Text = CleanName(name);
            lblMessage.Text = message;
            LayoutParts();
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
