using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class plantsCategorylist : UserControl
    {
        private static readonly string[] Keys =
        { "All", "Vegetable", "Herb", "Fruit", "Flower", "Pot", "Plot" };
        private static readonly string[] Titles =
            { "All", "Vegetables", "Herbs", "Fruits", "Flowers", "Pot", "Plot" };
        public event Action<string>? CategorySelected;   // raises "All", "Herb", "Pot", ...
        public plantsCategorylist()
        {
            InitializeComponent();
            categoryName.Cursor = Cursors.Hand;
            categoryName.Click += CategoryName_Click;
            Click += CategoryName_Click;
        }
        public static bool Matches(UserPlantRow r, string key) => key switch
        {
            "All" => true,
            "Vegetable" => r.Category.Equals("vegetable", StringComparison.OrdinalIgnoreCase),
            "Herb" => r.Category.Equals("herb", StringComparison.OrdinalIgnoreCase),
            "Fruit" => r.Category.Equals("fruit", StringComparison.OrdinalIgnoreCase)
                        || r.Category.Equals("berry", StringComparison.OrdinalIgnoreCase),
            "Flower" => r.Category.Equals("flower", StringComparison.OrdinalIgnoreCase),
            "Pot" => r.Location.StartsWith("Pot", StringComparison.OrdinalIgnoreCase),
            "Plot" => r.Location.StartsWith("Plot", StringComparison.OrdinalIgnoreCase),
            _ => true
        };

        public void SetData(List<UserPlantRow> rows)
        {
            var lines = Keys.Select((k, i) => $"{Titles[i]} ({rows.Count(r => Matches(r, k))})");
            categoryName.Text = string.Join(Environment.NewLine, lines);
        }

        private void CategoryName_Click(object? sender, EventArgs e)
        {
            // Y position of the click inside the label, divided by the height of one line
            var pt = categoryName.PointToClient(Cursor.Position);
            int line = pt.Y / categoryName.Font.Height;
            if (line >= 0 && line < Keys.Length)
                CategorySelected?.Invoke(Keys[line]);
        }
        public static string TitleFor(string key)
        {
            int i = Array.IndexOf(Keys, key);
            return i >= 0 ? Titles[i] : "All";
        }
    }
}
