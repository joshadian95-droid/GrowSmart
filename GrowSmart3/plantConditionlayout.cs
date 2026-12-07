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
        private static readonly Color HealthyBack = Color.FromArgb(17, 130, 55);
        private static readonly Color RottingBack = Color.FromArgb(98, 53, 1);

        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private int _targetX, _targetW;

        // distances taken from your design, so the look stays the same at any width
        private int _padRight;      // Rotting label to the card's right edge
        private int _gap;           // space between Healthy and Rotting
        private int _nameGap;       // space between the name and Healthy

        public int UserPlantId { get; private set; }
        public bool IsHealthy { get; private set; } = true;
        public event Action<int, bool>? StatusChanged;

        public plantConditionlayout()
        {
            InitializeComponent();

            // no fixed size here: the dashboard sets the card width
            _padRight = ClientSize.Width - lblRotting.Right;
            _gap = lblRotting.Left - lblHealthy.Right;
            _nameGap = lblHealthy.Left - plantName.Right;

            plantName.AutoSize = false;
            plantName.AutoEllipsis = true;

            lblHealthy.Cursor = lblRotting.Cursor = Cursors.Hand;
            lblHealthy.Click += (s, e) => Choose(true);
            lblRotting.Click += (s, e) => Choose(false);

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

            Resize += (s, e) => LayoutParts();
            LayoutParts();
        }

        private static int Step(int diff)
        {
            if (diff == 0) return 0;
            int s = (int)Math.Round(diff * 0.25);
            return s != 0 ? s : Math.Sign(diff);
        }

        // labels pinned right, name takes the rest, pill sits on the chosen label
        private void LayoutParts()
        {
            lblRotting.Left = ClientSize.Width - _padRight - lblRotting.Width;
            lblHealthy.Left = lblRotting.Left - _gap - lblHealthy.Width;
            plantName.Width = Math.Max(20, lblHealthy.Left - _nameGap - plantName.Left);

            ApplyStatus(IsHealthy, animate: false);
        }

        // call this after something else changed the card (for example a font change)
        public void RefreshPill() => LayoutParts();

        public void SetPlant(int userPlantId, string name, bool healthy = true)
        {
            UserPlantId = userPlantId;
            plantName.Text = CleanName(name);
            IsHealthy = healthy;
            LayoutParts();
        }

        // update from outside without raising StatusChanged
        public void SetHealthy(bool healthy)
        {
            if (healthy == IsHealthy) return;
            ApplyStatus(healthy, animate: true);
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

            // target in statuPill's own coordinates, even if the labels are nested
            Control host = statusPill.Parent!;
            _targetX = host.PointToClient(target.PointToScreen(Point.Empty)).X;
            _targetW = target.Width;
            statusPill.BackColor = healthy ? HealthyBack : RottingBack;

            if (!animate || !IsHandleCreated)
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
            var kept = text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                           .Where(w => !w.Any(char.IsDigit)).ToArray();
            string result = kept.Length > 0 ? string.Join(' ', kept) : text.Trim();
            return result.Trim();
        }
        private void plantName_Click(object sender, EventArgs e)
        {

        }
    }
}