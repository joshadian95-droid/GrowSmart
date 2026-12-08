using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using System.Reflection;
using System.Runtime.InteropServices;

namespace GrowSmart3

{

    public partial class Form2 : Form
    {
        private Image backgroundImage;

        public Form2()
        {
            InitializeComponent();
            userName.Text = $"Hello, {Session.Current?.Username}";
            logOutbutton.Cursor = Cursors.Hand;
            logOutbutton.Click += (s, e) => LogOut();
            backgroundImage = dashBoardPanel.BackgroundImage;
            dashBoardPanel.BackgroundImage = SetOpacity(backgroundImage, 0.4f);
            flpMyplants.FlowDirection = FlowDirection.TopDown;
            flpMyplants.WrapContents = false;
            Load += async (s, e) => await LoadMyPlantsAsync();
            // turn off horizontal scrolling, keep vertical
            flpMyplants.HorizontalScroll.Enabled = true;
            flpMyplants.HorizontalScroll.Visible = true;
            flpMyplants.HorizontalScroll.Maximum = 0;
            flpMyplants.AutoScroll = true;
            flpCondition.HorizontalScroll.Enabled = true;
            flpCondition.HorizontalScroll.Visible = false;
            flpCondition.HorizontalScroll.Maximum = 0;
            flpCondition.AutoScroll = true;   // set again so the change takes effect
            flpHarvestreminder.FlowDirection = FlowDirection.TopDown;
            flpHarvestreminder.WrapContents = false;
            flpHarvestreminder.AutoScroll = true;
            DoubleBuffered = true;
            EnableDoubleBuffer(dashBoardPanel, flpCondition, flpMyplants, flpHarvestreminder, calendarCell);
            UserPlantRepository.PlantsLoaded += OnPlantsLoaded;
            FormClosed += (s, e) => UserPlantRepository.PlantsLoaded -= OnPlantsLoaded;
            SetupNavigation();
            SetupCalendar();
            UserPlantRepository.HealthChanged += (id, healthy) =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action(() =>
                {
                    flpCondition.Controls.OfType<plantConditionlayout>()
                        .FirstOrDefault(c => c.UserPlantId == id)?.SetHealthy(healthy);
                }));
            };

            KeyDown += (s, e) =>
            {
                KeyDown += (s, e) =>
                {
                    if (e.KeyCode != Keys.Escape) return;
                    HideHarvestPopup();
                    _plantsView?.Hide();
                    _addPlantsView?.Hide();
                };
            };
            Click += (s, e) => { _addPlantsView?.Hide(); _plantsView?.Hide(); };
            _ready.Confirmed += async (r, qty) =>
            {
                _ready.Visible = false;

                var answer = MessageBox.Show(this,
                    $"Remove {r.DisplayName} from your dashboard?\n\n" +
                    "Yes: the harvest is done, remove it.\n" +
                    "No: keep it growing or schedule the next harvest.",
                    "Harvest saved", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (answer == DialogResult.Cancel) return;       // nothing is saved

                _harvestPopup?.RemoveTile(r.UserPlantId);
                try
                {
                    if (answer == DialogResult.Yes)
                        await UserPlantRepository.AddHarvestAsync(r, qty);
                    else
                        await UserPlantRepository.HarvestAndKeepGrowingAsync(r, qty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Could not save the harvest");
                }
            };
            Load += async (s, e) =>
            {
                await LoadMyPlantsAsync();
                foreach (var b in _sectionFactories.Keys) GetSection(b);   // build sections while idle
            };
            UserPlantRepository.WateredChanged += OnWatered;
            FormClosed += (s, e) => UserPlantRepository.WateredChanged -= OnWatered;
            plantNotification.Click += (s, e) => ToggleNotifications();
            Click += (s, e) => { if (_addPlantsView != null) _addPlantsView.Visible = false; };
            flpMyplants.Click += (s, e) => { if (_addPlantsView != null) _addPlantsView.Visible = false; };
            SetupScaling();
            flpCondition.Resize += (s, e) => FitWidth(flpCondition);
            flpMyplants.Resize += (s, e) => FitWidth(flpMyplants);
            flpHarvestreminder.Resize += (s, e) => FitWidth(flpHarvestreminder);
            Resize += (s, e) => PositionAddPlants();
            flpExpenselist.FlowDirection = FlowDirection.TopDown;
            flpExpenselist.WrapContents = false;
            flpExpenselist.AutoScroll = true;
            flpExpenselist.ClientSizeChanged += (s, e) => ResizeExpenseTiles();

            addFertilizer.Cursor = Cursors.Hand;
            addFertilizer.Click += addFertilizer_Click;
            UpdateTotalExpense();

        }
        private DateTime _calMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        public bool LoggedOut { get; private set; }   // Form1 reads this when Form2 closes
        private string? _rowsSignature;
        private bool _reloading;
        private readonly Dictionary<Button, Func<Control>> _sectionFactories = new();
        private readonly Dictionary<Button, Control> _sections = new();
        private Control? _currentSection;
        private List<UserPlantRow> _rows = new();
        private static readonly Color NavNormal = Color.FromArgb(247, 255, 243);
        private static readonly Color NavActive = Color.FromArgb(46, 151, 49);
        private addPlantspopup? _addPlantsView;
        private plantsView? _plantsView;
        private Button? _currentButton;
        private bool _animating;
        private readonly Dictionary<int, bool> _conditions = new();   // UserPlantId -> isHealthy
        private readonly HashSet<int> _notified = new();      // plants already announced today
        private readonly HashSet<int> _usedSlots = new();     // vertical positions in use
        private const int MaxToasts = 3;                     // don't flood the screen
        private const int MaxMyPlants = 3;
        private float _scale = 1f;
        private readonly Queue<UserPlantRow> _toastQueue = new();
        private int _activeToasts;
        private DateTime _notifiedDay = DateTime.Today;
        private DateTime _harvestShownDay;
        private allNotification? _allNotification;
        private List<UserPlantRow> _lastRows = new();
        private harvestDaypopup? _harvestPopup;
        private readonly readyToharvest _ready = new() { Visible = false };
        private bool _readyAdded;
        private readonly Dictionary<Control, Rectangle> _origBounds = new();
        private readonly Dictionary<Control, (Rectangle Bounds, Font Font)> _orig = new();
        private Size _origSize;
        private static string Signature(List<UserPlantRow> rows) => DateTime.Today.ToString("d") + "|" + string.Join("|", rows.Select(r => $"{r.UserPlantId},{r.DisplayName},{r.IsHealthy},{r.ExpectedHarvestDate:d},{r.NextWaterDate:d}"));
        private List<UserPlantRow> HarvestToday() => _rows.Where(r => r.ExpectedHarvestDate.Date == DateTime.Today).ToList();
        private void SetupScaling()
        {
            _origSize = dashBoardPanel.ClientSize;
            Capture(dashBoardPanel);
            dashBoardPanel.Resize += (s, e) => ScaleDashboard();
        }

        private void Capture(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                _orig[c] = (c.Bounds, c.Font);

                // don't go inside these: their children are created at runtime or have a fixed design
                if (c is FlowLayoutPanel or MonthCalendar or UserControl) continue;
                Capture(c);
            }
        }
        private void PositionAddPlants()
        {
            if (_addPlantsView is not { Visible: true }) return;

            bool both = _plantsView is { Visible: true };
            const int gap = 12;
            int total = _addPlantsView.Width + (both ? gap + _plantsView!.Width : 0);

            // center inside the content area (right of the nav bar), not the whole window
            Rectangle area = dashBoardPanel.Parent == this
                ? dashBoardPanel.Bounds
                : RectangleToClient(dashBoardPanel.Parent!.RectangleToScreen(dashBoardPanel.Bounds));

            int left = area.Left + (area.Width - total) / 2;
            left = Math.Max(area.Left, left);   // never push it under the nav bar

            _addPlantsView.Location = new Point(left,
                Math.Max(area.Top, area.Top + (area.Height - _addPlantsView.Height) / 2));

            if (both)
                _plantsView!.Location = new Point(_addPlantsView.Right + gap,
                    Math.Max(area.Top, area.Top + (area.Height - _plantsView.Height) / 2 - 100));
        }
        private void ScaleDashboard()
        {
            if (_origSize.Width == 0 || _origSize.Height == 0) return;

            float fx = (float)dashBoardPanel.ClientSize.Width / _origSize.Width;
            float fy = (float)dashBoardPanel.ClientSize.Height / _origSize.Height;
            float f = Math.Min(fx, fy);                     // text scales by the smaller factor

            if (Math.Abs(f - _scale) > 0.01f)
            {
                _scale = f;
                RescaleCards();
                _harvestPopup?.ApplyScale(_scale);
                CenterPopups();
                _allNotification?.ApplyScale(_scale);
                PositionNotifications();
                _ready.ApplyScale(_scale);
                if (_ready.Row != null && _harvestPopup?.FindTile(_ready.Row.UserPlantId) is { } t) PositionReady(t);
            }

            dashBoardPanel.SuspendLayout();
            foreach (var (c, o) in _orig)
            {
                var loc = new Point((int)(o.Bounds.X * fx), (int)(o.Bounds.Y * fy));

                if (c is MonthCalendar || c is Label { AutoSize: true })
                    c.Location = loc;                       // these size themselves
                else
                    c.Bounds = new Rectangle(loc,
                        new Size((int)(o.Bounds.Width * fx), (int)(o.Bounds.Height * fy)));

                if (c is Label or Button)
                {
                    float size = Math.Max(6f, o.Font.Size * f);
                    if (Math.Abs(c.Font.Size - size) > 0.5f)
                    {
                        var old = c.Font;
                        c.Font = new Font(o.Font.FontFamily, size, o.Font.Style);
                        if (!ReferenceEquals(old, o.Font)) old.Dispose();   // only dispose fonts we made
                    }
                }
            }
            dashBoardPanel.ResumeLayout();
            FitCalendarTiles();
        }
        
        private void RescaleCards()
        {
            foreach (var flp in new[] { flpCondition, flpMyplants, flpHarvestreminder, flpExpenselist })
            {
                flp.SuspendLayout();
                foreach (Control card in flp.Controls)
                {
                    CardScaler.Apply(card, _scale);
                    if (card is plantConditionlayout cond) cond.RefreshPill();
                }
                flp.ResumeLayout(true);
            }
        }
        private void PositionNotifications()
        {
            if (_allNotification is not { Visible: true }) return;

            // bell's bottom-left in Form2 coordinates
            Point p = PointToClient(plantNotification.Parent!.PointToScreen(
                new Point(plantNotification.Left, plantNotification.Bottom + 4)));

            // keep it inside the window
            int x = Math.Clamp(p.X, 0, Math.Max(0, ClientSize.Width - _allNotification.Width));
            int y = Math.Clamp(p.Y, 0, Math.Max(0, ClientSize.Height - _allNotification.Height));
            _allNotification.Location = new Point(x, y);
        }
        private void FitWidth(FlowLayoutPanel flp)
        {
            // reserve room for the vertical scrollbar only when it is showing
            int bar = flp.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
            int inner = flp.ClientSize.Width - flp.Padding.Horizontal - bar;

            flp.SuspendLayout();
            foreach (Control c in flp.Controls)
            {
                int w = Math.Max(50, inner - c.Margin.Horizontal);
                c.MinimumSize = Size.Empty;
                c.MaximumSize = Size.Empty;
                c.Width = w;
                c.MinimumSize = c.MaximumSize = c.Size;   // keep the card locked at this width
            }
            flp.ResumeLayout(true);
        }
        private void CenterPopups()
        {
            if (_harvestPopup is { Visible: true })
                _harvestPopup.Location = new Point(
                    (ClientSize.Width - _harvestPopup.Width) / 2,
                    (ClientSize.Height - _harvestPopup.Height) / 2);
        }
        private static Bitmap SetOpacity(Image image, float opacity)
        {
            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (ImageAttributes attributes = new ImageAttributes())
            {
                ColorMatrix matrix = new ColorMatrix { Matrix33 = opacity };
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                g.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height),
                            0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
            return bmp;
        }
        private void SetupCalendar()
        {
            calendarCell.FlowDirection = FlowDirection.LeftToRight;
            calendarCell.WrapContents = true;
            calendarCell.AutoScroll = false;
            calendarCell.Padding = Padding.Empty;
            calendarCell.Resize += (s, e) => FitCalendarTiles();

            btnNextmonth.Click += (s, e) => ShowCalendarMonth(_calMonth.AddMonths(1));
            btnPreviousmonth.Click += (s, e) => ShowCalendarMonth(_calMonth.AddMonths(-1));

            ShowCalendarMonth(_calMonth);
        }
        private void AlignWeekdayLabels()
        {
            Label[] days = { lblSun, lblMon, lblTue, lblWed, lblThu, lblFri, lblSat };   // your label names
            int w = calendarCell.ClientSize.Width / 7;
            for (int i = 0; i < 7; i++)
            {
                days[i].AutoSize = false;
                days[i].TextAlign = ContentAlignment.MiddleCenter;
                days[i].SetBounds(calendarCell.Left + i * w, days[i].Top, w, days[i].Height);
            }
        }
        private void ShowCalendarMonth(DateTime month)
        {
            _calMonth = new DateTime(month.Year, month.Month, 1);
            lblDate.Text = _calMonth.ToString("MMMM yyyy");

            calendarCell.SuspendLayout();

            if (calendarCell.Controls.Count != 42)
            {
                foreach (Control c in calendarCell.Controls.Cast<Control>().ToList())
                {
                    calendarCell.Controls.Remove(c);
                    c.Dispose();
                }
                for (int i = 0; i < 42; i++)
                {
                    var tile = new plantDatetile { Margin = Padding.Empty };
                    tile.DayClicked += d =>
                        ShowHarvestPopup(_rows.Where(r => r.ExpectedHarvestDate.Date == d.Date).ToList());
                    calendarCell.Controls.Add(tile);
                }
            }

            DateTime start = _calMonth.AddDays(-(int)_calMonth.DayOfWeek);
            for (int i = 0; i < 42; i++)
            {
                var tile = (plantDatetile)calendarCell.Controls[i];
                DateTime date = start.AddDays(i);
                tile.SetDay(date, date.Month == _calMonth.Month);
                tile.SetPlants(_rows.Where(r => r.ExpectedHarvestDate.Date == date).ToList());
            }

            calendarCell.ResumeLayout(true);
            FitCalendarTiles();
        }

        // 7 tiles per row, 6 rows: sizes come from the panel
        private void FitCalendarTiles()
        {
            int w = calendarCell.ClientSize.Width / 7;
            int h = calendarCell.ClientSize.Height / 5;
            if (w < 8 || h < 8) return;

            calendarCell.SuspendLayout();
            foreach (Control t in calendarCell.Controls) t.Size = new Size(w, h);
            calendarCell.ResumeLayout(true);
            AlignWeekdayLabels();
        }
        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private async Task<bool> ShowSection(Control section, Button active)
        {
            if (_animating || ReferenceEquals(_currentSection, section)) return false;

            foreach (var b in _sectionFactories.Keys)
                b.BackColor = b == active ? NavActive : NavNormal;

            var prev = _currentSection;
            var prevButton = _currentButton;
            _currentSection = section;
            _currentButton = active;

            if (prev == null)
            {
                section.Visible = true;
                section.BringToFront();
                return true;
            }

            int dir = (prevButton != null && active.Top < prevButton.Top) ? -1 : 1;
            await SlideAsync(prev, section, dir);
            return true;
        }

        private async Task SlideAsync(Control prev, Control next, int dir)
        {
            _animating = true;
            Rectangle area = prev.Bounds;
            DockStyle prevDock = prev.Dock, nextDock = next.Dock;
            try
            {
                prev.Dock = next.Dock = DockStyle.None;
                next.Bounds = new Rectangle(area.X, area.Y + dir * area.Height, area.Width, area.Height);
                next.Visible = true;
                next.BringToFront();

                const int duration = 250;
                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (sw.ElapsedMilliseconds < duration)
                {
                    double t = sw.ElapsedMilliseconds / (double)duration;
                    double eased = 1 - Math.Pow(1 - t, 3);
                    int offset = (int)(area.Height * eased);
                    next.Top = area.Y + dir * (area.Height - offset);
                    prev.Top = area.Y - dir * offset;
                    await Task.Delay(10);
                }
            }
            finally
            {
                prev.Visible = false;
                prev.Bounds = area;
                next.Bounds = area;
                prev.Dock = prevDock;
                next.Dock = nextDock;
                _animating = false;
            }
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            
        }

        private void btnMyplants_Click(object sender, EventArgs e)
        {
           
        }

        private void btnHarvestlog_Click(object sender, EventArgs e)
        {
            //ShowSection(harvestLogPanel, btnHarvestlog);
        }

        private void btnNewPlant_Click(object sender, EventArgs e)
        {
            ShowAddPlants();
        }
        private void ShowAddPlants()
        {
            if (_addPlantsView == null)
            {
                _addPlantsView = new addPlantspopup { Visible = false };
                _addPlantsView.PlantSelected += ShowPlantsView;
                Controls.Add(_addPlantsView);
            }

            _plantsView?.Hide();            // start from the list alone
            _addPlantsView.Show();
            _addPlantsView.BringToFront();
            PositionAddPlants();
        }
        private void ShowPlantsView(PlantTypeItem plant)
        {
            if (_plantsView == null)
            {
                _plantsView = new plantsView { Visible = false };
                _plantsView.PlantSaved += async () =>      // subscribed once, here
                {
                    _addPlantsView?.Hide();
                    _plantsView.Hide();
                    await LoadMyPlantsAsync();
                };
                Controls.Add(_plantsView);
            }

            _plantsView.SetPlant(plant);
            _plantsView.Show();
            _plantsView.BringToFront();
            PositionAddPlants();            // re-centers the pair
        }

        private void flpMyplants_Paint(object sender, PaintEventArgs e)
        {

        }
       
        private async Task LoadMyPlantsAsync()
        {
            try
            {
                var rows = await UserPlantRepository.GetGrowingAsync();
                ApplyRows(rows);   // ApplyRows already rescales and fits widths
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not load My Plants");
            }
        }
        private void LoadMyPlantsList(List<UserPlantRow> rows)
        {
            flpMyplants.SuspendLayout();
            foreach (Control c in flpMyplants.Controls.Cast<Control>().ToList())
            {
                flpMyplants.Controls.Remove(c);
                c.Dispose();
            }

            // rows are newest first, so Take(3) gives the 3 latest plants
            foreach (var row in rows.Take(MaxMyPlants))
            {
                var item = new plantsListlayout();
                item.SetPlant(row);
                flpMyplants.Controls.Add(item);
            }
            flpMyplants.ResumeLayout();
        }
        private void ApplyRows(List<UserPlantRow> rows)
        {

            _rows = rows;
            string sig = Signature(rows);
            bool changed = sig != _rowsSignature;
            _rowsSignature = sig;

            if (changed)
            {
                SetRedraw(dashBoardPanel, false);        // no repaints while rebuilding
                try
                {
                    ShowCalendarMonth(_calMonth);
                    LoadConditionList(rows);
                    LoadMyPlantsList(rows);
                    LoadHarvestReminders(rows);
                    LoadFertilizersAsync();
                    RescaleCards();
                    FitWidth(flpCondition);
                    FitWidth(flpMyplants);
                    FitWidth(flpHarvestreminder);
                    FitWidth(flpExpenselist);
                }
                finally { SetRedraw(dashBoardPanel, true); }
            }

            if (_harvestShownDay != DateTime.Today)
            {
                var today = HarvestToday();
                if (today.Count > 0)
                {
                    _harvestShownDay = DateTime.Today;
                    ShowHarvestPopup(today);
                }
            }
            _lastRows = rows;
            _allNotification?.SetReminders(rows);
            ShowWaterNotifications(rows);
        }
        private void LoadConditionList(List<UserPlantRow> rows)
        {
            flpCondition.SuspendLayout();
            foreach (Control c in flpCondition.Controls.Cast<Control>().ToList())
            {
                flpCondition.Controls.Remove(c);
                c.Dispose();
            }

            foreach (var row in rows)
            {
                var card = new plantConditionlayout();
                card.SetPlant(row.UserPlantId, row.DisplayName, row.IsHealthy);   // saved state
                card.StatusChanged += OnConditionChanged;                         // save on click
                flpCondition.Controls.Add(card);
            }
            flpCondition.ResumeLayout();
        }
        private void OnPlantsLoaded(List<UserPlantRow> rows)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(new Action(() => ApplyRows(rows)));
            else ApplyRows(rows);
        }
        private async void OnConditionChanged(int userPlantId, bool isHealthy)
        {
            try
            {
                if (!isHealthy)
                {
                    string name = _rows.FirstOrDefault(r => r.UserPlantId == userPlantId)?.DisplayName
                                  ?? "This plant";

                    var answer = MessageBox.Show(this,
                        $"{name} is rotting.\n\nDo you want to delete it?\n\n" +
                        "Yes: remove it from your plants.\n" +
                        "No: keep it and mark it as rotting.",
                        "Plant is rotting", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (answer == DialogResult.Yes)
                    {
                        _harvestPopup?.RemoveTile(userPlantId);        // in case today's harvest popup is open
                        await UserPlantRepository.RemovePlantAsync(userPlantId);
                        return;
                    }
                }

                await UserPlantRepository.SetHealthAsync(userPlantId, isHealthy);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not save plant condition");
            }
        }
        private const int HarvestWindowDays = 180;   // "near harvest" = within a week (or overdue)

        private void LoadHarvestReminders(List<UserPlantRow> rows)
        {
            flpHarvestreminder.SuspendLayout();
            foreach (Control c in flpHarvestreminder.Controls.Cast<Control>().ToList())
            {
                flpHarvestreminder.Controls.Remove(c);
                c.Dispose();
            }

            var near = rows
                .Where(r => (r.ExpectedHarvestDate.Date - DateTime.Today).Days <= HarvestWindowDays)
                .OrderBy(r => r.ExpectedHarvestDate);

            foreach (var row in near)
            {
                var card = new harvestReminderlayout();
                card.SetPlant(row.UserPlantId, row.DisplayName, row.ExpectedHarvestDate);
                card.DayClicked += day => ShowHarvestPopup(_rows.Where(r => r.ExpectedHarvestDate.Date == day.Date).ToList());
                flpHarvestreminder.Controls.Add(card);
            }
            flpHarvestreminder.ResumeLayout();
        }
        private void ShowHarvestPopup(List<UserPlantRow> plants)
        {
            if (plants.Count == 0) return;

            if (_harvestPopup == null)
            {
                _harvestPopup = new harvestDaypopup { Visible = false };
                _harvestPopup.Click += (s, e) => HideHarvestPopup();
                Controls.Add(_harvestPopup);
                _harvestPopup.ReadyRequested += ShowReadyToHarvest;
                _harvestPopup.NotYetRequested += async row => await PostponeAsync(row);
                _harvestPopup.TileDismissed += id =>
                {
                    if (_ready.Row?.UserPlantId == id)   // only close it if it is showing this plant
                        _ready.Visible = false;
                };
            }

            _harvestPopup.SetDay(plants);
            _harvestPopup.Visible = true;
            _harvestPopup.BringToFront();
            CenterPopups();
        }
        private async Task PostponeAsync(UserPlantRow row)
        {
            // the quantity popup may be open for this plant
            if (_ready.Visible && _ready.Row?.UserPlantId == row.UserPlantId)
                _ready.Visible = false;

            // block double clicks, because a second postpone would add the extra days again
            var tile = _harvestPopup?.FindTile(row.UserPlantId);
            if (tile != null) tile.Enabled = false;

            try
            {
                await UserPlantRepository.PostponeHarvestAsync(row.UserPlantId);
                _harvestPopup?.RemoveTile(row.UserPlantId);      // its date moved, so it leaves this popup
            }
            catch (Exception ex)
            {
                if (tile is { IsDisposed: false }) tile.Enabled = true;
                MessageBox.Show(this, ex.Message, "Could not change the harvest date");
            }
        }
        private void HideHarvestPopup()
        {
            if (_harvestPopup != null) _harvestPopup.Visible = false;
        }
        private void SetupNavigation()
        {
            _sectionFactories[btnDashboard] = () => dashBoardPanel;      // Panel, already on the form
            _sectionFactories[btnMyplants] = () => new myPlantssection(); // UserControl, created on demand
            _sectionFactories[btnDashboard] = () => dashBoardPanel;
            _sectionFactories[btnMyplants] = () => new myPlantssection();
            _sectionFactories[btnHarvestlog] = () => new harvestLogs();
            foreach (var btn in _sectionFactories.Keys)
                btn.Click += NavButton_Click;

            // start on the dashboard
            _sections[btnDashboard] = dashBoardPanel;
            _ = ShowSection(dashBoardPanel, btnDashboard);
        }
        private Control GetSection(Button btn)
        {
            if (_sections.TryGetValue(btn, out var section)) return section;

            section = _sectionFactories[btn]();
            if (!ReferenceEquals(section, dashBoardPanel))
            {
                section.Dock = dashBoardPanel.Dock;
                section.Bounds = dashBoardPanel.Bounds;
                section.Anchor = dashBoardPanel.Anchor;
                section.Visible = false;
                EnableDoubleBuffer(section);
                dashBoardPanel.Parent!.Controls.Add(section);
                _ = section.Handle;          // create the window now, not mid-animation
            }
            _sections[btn] = section;
            return section;
        }
        private async void NavButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            var section = GetSection(btn);
            if (!await ShowSection(section, btn)) return;   // same section or busy: do nothing

            try
            {
                if (section is harvestLogs logs) await logs.LoadAsync();
                else if (ReferenceEquals(section, dashBoardPanel)) await LoadMyPlantsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not load section");
            }
        }
        private void ShowWaterNotifications(List<UserPlantRow> rows)
        {
            if (_notifiedDay != DateTime.Today) { _notified.Clear(); _notifiedDay = DateTime.Today; }

            foreach (var row in rows.Where(r => r.NextWaterDate.Date <= DateTime.Today))
                if (_notified.Add(row.UserPlantId))      // false if already announced today
                    _toastQueue.Enqueue(row);

            _ = PumpToastsAsync();
        }
        private void OnWatered(int userPlantId)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(async () => await LoadMyPlantsAsync()));
        }
        private bool _pumping;

        private async Task PumpToastsAsync()
        {
            if (_pumping) return;                        // one pump loop at a time
            _pumping = true;
            try
            {
                while (_toastQueue.Count > 0 && !IsDisposed)
                {
                    if (_activeToasts >= MaxToasts)
                    {
                        await Task.Delay(200);           // wait for a slot to free up
                        continue;
                    }

                    var row = _toastQueue.Dequeue();
                    _activeToasts++;
                    _ = ShowToastAndReleaseAsync(row);
                    await Task.Delay(350);               // small gap so they cascade in
                }
            }
            finally { _pumping = false; }
        }

        private async Task ShowToastAndReleaseAsync(UserPlantRow row)
        {
            try { await ShowToastAsync(row); }
            finally { _activeToasts--; }
        }

        private async Task ShowToastAsync(UserPlantRow row)
        {
            var toast = new popupNotiflayout();
            bool overdue = row.NextWaterDate.Date < DateTime.Today;
            toast.SetPlant(row.DisplayName, overdue ? "Overdue for water" : "Need water");

            int slot = 0;
            while (_usedSlots.Contains(slot)) slot++;
            _usedSlots.Add(slot);

            int y = 16 + slot * (toast.Height + 8);
            int hiddenX = ClientSize.Width;
            int shownX = ClientSize.Width - toast.Width - 16;

            toast.Location = new Point(hiddenX, y);
            Controls.Add(toast);
            toast.BringToFront();

            try
            {
                await SlideXAsync(toast, hiddenX, shownX, 300);   // slide in
                await Task.Delay(4000);                           // stay visible
                await SlideXAsync(toast, shownX, hiddenX, 250);   // slide out
            }
            finally
            {
                _usedSlots.Remove(slot);
                if (!IsDisposed) Controls.Remove(toast);
                toast.Dispose();
            }
        }

        private static async Task SlideXAsync(Control c, int from, int to, int ms)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < ms)
            {
                if (c.IsDisposed) return;
                double t = sw.ElapsedMilliseconds / (double)ms;
                double eased = 1 - Math.Pow(1 - t, 3);            // fast start, soft landing
                c.Left = from + (int)((to - from) * eased);
                await Task.Delay(10);
            }
            if (!c.IsDisposed) c.Left = to;
        }
        private void ToggleNotifications()
        {
            if (_allNotification == null)
            {
                _allNotification = new allNotification
                {
                    Dock = DockStyle.None,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left,
                    Visible = false
                };
                Controls.Add(_allNotification);
            }

            if (_allNotification.Visible) { _allNotification.Visible = false; return; }

            _allNotification.SetReminders(_lastRows);

            // position just under the bell, in Form2 coordinates
            _allNotification.ApplyScale(_scale);          // right after the panel is created or before showing
            _allNotification.SetReminders(_lastRows);
            _allNotification.Visible = true;
            _allNotification.BringToFront();
            PositionNotifications();
        }
        private void ShowReadyToHarvest(UserPlantRow row)
        {
            
            if (!_readyAdded)
            {
                _ready.Confirmed += (r, qty) =>
                {
                    _ready.Visible = false;
                    _harvestPopup?.RemoveTile(r.UserPlantId);   // harvested, so the tile goes away
                                                                // TODO: save qty to the database here
                };
                Controls.Add(_ready);
                _readyAdded = true;
            }

            _ready.ApplyScale(_scale);
            _ready.SetPlant(row);
            _ready.Visible = true;
            _ready.BringToFront();

            var tile = _harvestPopup?.FindTile(row.UserPlantId);
            if (tile != null) PositionReady(tile);
        }
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;   // WS_EX_COMPOSITED
                return cp;
            }
        }

        private static void EnableDoubleBuffer(params Control[] controls)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var c in controls) prop?.SetValue(c, true);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;

        private static void SetRedraw(Control c, bool on)
        {
            SendMessage(c.Handle, WM_SETREDRAW, on ? (IntPtr)1 : IntPtr.Zero, IntPtr.Zero);
            if (on) c.Invalidate(true);
        }
        private void PositionReady(Control tile)
        {
            if (_harvestPopup == null || !_ready.Visible) return;

            // tile's position in Form2 coordinates
            Point t = PointToClient(tile.Parent!.PointToScreen(tile.Location));

            int x = t.X + tile.Width + 8;                  // right next to the tile
            int y = t.Y;

            // if it would run off the right edge, put it on the left of the tile instead
            if (x + _ready.Width > ClientSize.Width)
                x = Math.Max(0, t.X - _ready.Width - 8);

            y = Math.Clamp(y, 0, Math.Max(0, ClientSize.Height - _ready.Height));
            _ready.Location = new Point(x, y);
        }
        private async void addFertilizer_Click(object? sender, EventArgs e)
        {
            using var dlg = new AddFertilizerDialog();
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                await UserPlantRepository.AddFertilizerAsync(dlg.FertilizerName, dlg.Price);
                await LoadFertilizersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not save fertilizer",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadFertilizersAsync()
        {
            var items = await UserPlantRepository.GetFertilizersAsync();

            flpExpenselist.SuspendLayout();
            foreach (Control c in flpExpenselist.Controls.Cast<Control>().ToList())
            {
                flpExpenselist.Controls.Remove(c);
                c.Dispose();
            }

            foreach (var f in items)
            {
                var tile = new Fertilizertile();
                tile.SetFertilizer(f.Name, f.Price);
                flpExpenselist.Controls.Add(tile);
            }
            flpExpenselist.ResumeLayout();

            ResizeExpenseTiles();
            UpdateTotalExpense();
        }

        private void ResizeExpenseTiles()
        {
            int width = flpExpenselist.ClientSize.Width;
            flpExpenselist.SuspendLayout();
            foreach (Control c in flpExpenselist.Controls)
                c.Width = width - c.Margin.Horizontal;
            flpExpenselist.ResumeLayout();
        }

        private void UpdateTotalExpense()
        {
            decimal total = flpExpenselist.Controls.OfType<Fertilizertile>().Sum(t => t.Price);
            totalExpense.Text = $"Total: {total.ToString("C", Fertilizertile.Peso)}";
        }
        private void LogOut()
        {
            var answer = MessageBox.Show(this, "Do you want to log out?", "Log out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            Session.Current = null;      // nobody is logged in any more
            LoggedOut = true;
            Close();                     // Form1 sees LoggedOut and shows itself again
        }
    }
}
