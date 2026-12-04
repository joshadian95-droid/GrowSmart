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
    public partial class plantConditionlayout : UserControl
    {
        private static readonly Color HealthyBack = Color.FromArgb(45, 69, 47);
        private static readonly Color RottingBack = Color.FromArgb(98, 53, 1);

        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private int _targetX;
        private int _targetW;

        public int UserPlantId { get; private set; }
        public bool IsHealthy { get; private set; } = true;
        public event Action<int, bool>? StatusChanged;   // plant id, isHealthy

        public plantConditionlayout()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.None;
            MinimumSize = MaximumSize = new Size(231, 53);

            plantName.AutoSize = false;
            plantName.AutoEllipsis = true;

            lblHealthy.Cursor = lblRotting.Cursor = Cursors.Hand;
            lblHealthy.Click += (s, e) => Choose(true);
            lblRotting.Click += (s, e) => Choose(false);

            // ease toward the target: moves fast first, then slows down
            _timer.Tick += (s, e) =>
            {
                int dx = _targetX - statusPill.Left;
                int dw = _targetW - statusPill.Width;

                if (Math.Abs(dx) <= 1 && Math.Abs(dw) <= 1)
                {
                    statusPill.Left = _targetX;
                    statusPill.Width = _targetW;
                    _timer.Stop();
                    return;
                }

                statusPill.Left += Step(dx);
                statusPill.Width += Step(dw);
            };
            Disposed += (s, e) => _timer.Dispose();

            ApplyStatus(true, animate: false);
        }

        private static int Step(int diff)
        {
            if (diff == 0) return 0;
            int s = (int)Math.Round(diff * 0.25);
            return s != 0 ? s : Math.Sign(diff);
        }

        public void SetPlant(int userPlantId, string name, bool healthy = true)
        {
            UserPlantId = userPlantId;
            plantName.Text = CleanName(name);
            ApplyStatus(healthy, animate: false);   // no sliding when the row first appears
        }

        private void Choose(bool healthy)
        {
            if (healthy == IsHealthy) return;
            ApplyStatus(healthy, animate: true);
            StatusChanged?.Invoke(UserPlantId, healthy);
        }

        private void ApplyStatus(bool healthy, bool animate)
        {
            IsHealthy = healthy;
            Label target = healthy ? lblHealthy : lblRotting;

            // target position in statusPill's own coordinate system,
            // correct even if the labels are nested in another container
            Control host = statusPill.Parent!;
            _targetX = host.PointToClient(target.PointToScreen(Point.Empty)).X;
            _targetW = target.Width;

            statusPill.BackColor = healthy ? HealthyBack : RottingBack;

            if (!animate)
            {
                _timer.Stop();
                statusPill.Left = _targetX;
                statusPill.Width = _targetW;
                return;
            }
            _timer.Start();
        }

        private static string CleanName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";

            string text = Regex.Replace(name, @"\s*\([^)]*\)", "");

            int open = text.IndexOf('(');
            if (open >= 0) text = text[..open];

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var kept = words.Where(w => !w.Any(char.IsDigit)).ToArray();

            string result = kept.Length > 0 ? string.Join(' ', kept) : text.Trim();
            return result.Trim();
        }
        // update from outside without raising StatusChanged (no save loop)
        public void SetHealthy(bool healthy)
        {
            if (healthy == IsHealthy) return;
            ApplyStatus(healthy, animate: true);
        }
        private void plantName_Click(object sender, EventArgs e)
        {

        }
    }
}