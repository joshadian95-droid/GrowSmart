using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
namespace GrowSmart3
{
    public partial class harvestLogs : UserControl
    {
        private readonly ScaleHelper _scaler;
        private readonly FlowLayoutPanel _list;
        public harvestLogs()
        {
            InitializeComponent();
            plantsHarvestlist.FlowDirection = FlowDirection.TopDown;
            plantsHarvestlist.WrapContents = false;
            plantsHarvestlist.AutoScroll = true;
            harvestExport.Click += harvestExport_Click;
            UserPlantRepository.HarvestsChanged += OnHarvestsChanged;
            Disposed += (s, e) => UserPlantRepository.HarvestsChanged -= OnHarvestsChanged;
            _list = ControlTree.All(this).OfType<FlowLayoutPanel>().First();
            _list.FlowDirection = FlowDirection.TopDown;
            _list.WrapContents = false;
            _list.AutoScroll = true;

            _scaler = new ScaleHelper(this);       // captures the layout at its design size
            Resize += (s, e) => ScaleSection();
            _list.Resize += (s, e) => FitRows();
        }
        private void OnHarvestsChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(async () => await LoadAsync()));
        }

        public async Task LoadAsync()
        {
            try
            {
                var logs = await UserPlantRepository.GetHarvestsAsync();

                plantsHarvestlist.SuspendLayout();

                foreach (Control c in plantsHarvestlist.Controls.Cast<Control>().ToList())
                {
                    plantsHarvestlist.Controls.Remove(c);
                    c.Dispose();
                    RescaleRows();
                    FitRows();
                }

                foreach (var h in logs)
                {
                    var tile = new harvestedPlantstile();
                    tile.SetHarvest(h);
                    plantsHarvestlist.Controls.Add(tile);
                    RescaleRows();
                    FitRows();
                }
                plantsHarvestlist.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not load harvests");
            }
        }
        private async void harvestExport_Click(object sender, EventArgs e)
        {
            harvestExport.Enabled = false;
            try
            {
                var logs = (await UserPlantRepository.GetHarvestsAsync()).ToList();
                var fertilizers = await UserPlantRepository.GetFertilizersAsync();

                if (logs.Count == 0 && fertilizers.Count == 0)
                {
                    MessageBox.Show(this, "There is nothing to export.", "Export",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var sfd = new SaveFileDialog
                {
                    Filter = "CSV file (*.csv)|*.csv",
                    FileName = $"GrowSmart_{DateTime.Now:yyyyMMdd}.csv"
                };
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                var inv = CultureInfo.InvariantCulture;
                var sb = new StringBuilder();

                sb.AppendLine("Harvest Log");
                sb.AppendLine("Date,Plant,Quantity");
                foreach (var h in logs)
                {
                    // TODO: adjust these property names to match your harvest model
                    sb.AppendLine(string.Join(",",
                        $"{h.HarvestDate:yyyy-MM-dd}",
                        Escape(h.PlantName),
                        Convert.ToString(h.Quantity, inv)));
                }

                sb.AppendLine();
                sb.AppendLine("Fertilizer Expenses");
                sb.AppendLine("Date,Fertilizer,Price");
                foreach (var f in fertilizers)
                {
                    sb.AppendLine(string.Join(",",
                        $"{f.CreatedAt.ToLocalTime():yyyy-MM-dd}",
                        Escape(f.Name),
                        f.Price.ToString("0.00", inv)));
                }
                sb.AppendLine($"Total,,{fertilizers.Sum(f => f.Price).ToString("0.00", inv)}");

                await File.WriteAllTextAsync(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                MessageBox.Show(this, "Exported successfully.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException)
            {
                MessageBox.Show(this, "Could not write the file. Is it open in Excel?", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not export",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                harvestExport.Enabled = true;
            }
        }
        private void ScaleSection()
        {
            if (_scaler.OriginalSize.IsEmpty || ClientSize.Width == 0 || ClientSize.Height == 0) return;

            float f = Math.Min((float)ClientSize.Width / _scaler.OriginalSize.Width,
                               (float)ClientSize.Height / _scaler.OriginalSize.Height);

            if (_scaler.Apply(f, f)) RescaleRows();    // one factor, so header and rows stay aligned
            FitRows();
        }

        // call this after the rows are built, and when the scale changes
        private void RescaleRows()
        {
            _list.SuspendLayout();
            foreach (Control row in _list.Controls)
                CardScaler.Apply(row, _scaler.Scale);
            _list.ResumeLayout(true);
        }

        private void FitRows()
        {
            int bar = _list.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
            int inner = _list.ClientSize.Width - _list.Padding.Horizontal - bar;

            _list.SuspendLayout();
            foreach (Control c in _list.Controls)
            {
                int w = Math.Max(50, inner - c.Margin.Horizontal);
                c.MinimumSize = c.MaximumSize = Size.Empty;
                c.Width = w;
                c.MinimumSize = c.MaximumSize = c.Size;
            }
            _list.ResumeLayout(true);
        }
        private static string Escape(string? value)
        {
            value ??= "";
            return value.Contains(',') || value.Contains('"') || value.Contains('\n')
                ? $"\"{value.Replace("\"", "\"\"")}\""
                : value;
        }
    }
}
