namespace GrowSmart3
{
    public class AddFertilizerDialog : Form
    {
        private readonly TextBox _name = new() { Width = 220 };
        private readonly NumericUpDown _price = new()
        {
            Width = 220,
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 1000000,
            ThousandsSeparator = true
        };

        public string FertilizerName => _name.Text.Trim();
        public decimal Price => _price.Value;

        public AddFertilizerDialog()
        {
            Text = "Add Fertilizer";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(12);

            var ok = new Button { Text = "Add", DialogResult = DialogResult.OK, AutoSize = true };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            AcceptButton = ok;
            CancelButton = cancel;

            var buttons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Anchor = AnchorStyles.Right
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(ok);

            var layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, RowCount = 3 };
            layout.Controls.Add(new Label { Text = "Fertilizer name", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            layout.Controls.Add(_name, 1, 0);
            layout.Controls.Add(new Label { Text = "Price (₱)", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            layout.Controls.Add(_price, 1, 1);
            layout.Controls.Add(buttons, 1, 2);
            Controls.Add(layout);

            FormClosing += (s, e) =>
            {
                if (DialogResult == DialogResult.OK && string.IsNullOrWhiteSpace(_name.Text))
                {
                    MessageBox.Show(this, "Please enter the fertilizer name.", "Add Fertilizer",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    _name.Focus();
                }
            };
        }
    }
}