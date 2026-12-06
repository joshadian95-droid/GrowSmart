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

namespace GrowSmart3

{

    public partial class Form2 : Form
    {
        private Image backgroundImage;

        public Form2()
        {
            InitializeComponent();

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
            flpCondition.HorizontalScroll.Enabled = false;
            flpCondition.HorizontalScroll.Visible = false;
            flpCondition.HorizontalScroll.Maximum = 0;
            flpCondition.AutoScroll = false;   // set again so the change takes effect
            flpHarvestreminder.FlowDirection = FlowDirection.TopDown;
            flpHarvestreminder.WrapContents = false;
            flpHarvestreminder.AutoScroll = true;
            UserPlantRepository.PlantsLoaded += OnPlantsLoaded;
            FormClosed += (s, e) => UserPlantRepository.PlantsLoaded -= OnPlantsLoaded;
            SetupNavigation();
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
                if (e.KeyCode == Keys.Escape) {HideHarvestPopup(); 
                    
                }
            };
            _ready.Confirmed += async (r, qty) =>
            {
                _ready.Visible = false;
                _harvestPopup?.RemoveTile(r.UserPlantId);
                try
                {
                    await UserPlantRepository.AddHarvestAsync(r, qty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Could not save the harvest");
                }
            };
            plantNotification.Click += (s, e) => ToggleNotifications();
            Click += (s, e) => { if (_addPlantsView != null) _addPlantsView.Visible = false; };
            flpMyplants.Click += (s, e) => { if (_addPlantsView != null) _addPlantsView.Visible = false; };

        }
        private bool _reloading;
        private readonly Dictionary<Button, Func<Control>> _sectionFactories = new();
        private readonly Dictionary<Button, Control> _sections = new();
        private Control? _currentSection;
        private List<UserPlantRow> _rows = new();
        private static readonly Color NavNormal = Color.FromArgb(45, 69, 47);
        private static readonly Color NavActive = Color.FromArgb(202, 219, 183);
        private addPlantspopup? _addPlantsView;
        private plantsView? _plantsView;
        private Button? _currentButton;
        private bool _animating;
        private readonly Dictionary<int, bool> _conditions = new();   // UserPlantId -> isHealthy
        private readonly HashSet<int> _notified = new();      // plants already announced today
        private readonly HashSet<int> _usedSlots = new();     // vertical positions in use
        private const int MaxToasts = 3;                     // don't flood the screen
        private const int MaxMyPlants = 10;
        private readonly Queue<UserPlantRow> _toastQueue = new();
        private int _activeToasts;
        private DateTime _notifiedDay = DateTime.Today;
        private DateTime _harvestShownDay;
        private allNotification? _allNotification;
        private List<UserPlantRow> _lastRows = new();
        private harvestDaypopup? _harvestPopup;
        private readonly readyToharvest _ready = new() { Visible = false };
        private bool _readyAdded;
        private List<UserPlantRow> HarvestToday() => _rows.Where(r => r.ExpectedHarvestDate.Date == DateTime.Today).ToList();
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

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void ShowSection(Control section, Button active)
        {
            if (_animating || ReferenceEquals(_currentSection, section)) return;

            // nav highlight right away
            foreach (var b in _sectionFactories.Keys)
                b.BackColor = b == active ? NavActive : NavNormal;

            var prev = _currentSection;
            var prevButton = _currentButton;
            _currentSection = section;
            _currentButton = active;

            // first call (startup): no animation
            if (prev == null)
            {
                section.Visible = true;
                section.BringToFront();
                return;
            }

            // slide direction follows the button order: lower button = slide up, higher = slide down
            int dir = (prevButton != null && active.Top < prevButton.Top) ? -1 : 1;
            await SlideAsync(prev, section, dir);
        }

        private async Task SlideAsync(Control prev, Control next, int dir)
        {
            _animating = true;

            Rectangle area = prev.Bounds;                 // the area both sections share
            DockStyle prevDock = prev.Dock, nextDock = next.Dock;
            prev.Dock = next.Dock = DockStyle.None;       // docked controls can't be moved

            next.Bounds = new Rectangle(area.X, area.Y + dir * area.Height, area.Width, area.Height);
            next.Visible = true;
            next.BringToFront();

            const int duration = 250;                     // milliseconds
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < duration)
            {
                double t = sw.ElapsedMilliseconds / (double)duration;
                double eased = 1 - Math.Pow(1 - t, 3);    // fast start, slow finish
                int offset = (int)(area.Height * eased);

                next.Top = area.Y + dir * (area.Height - offset);
                prev.Top = area.Y - dir * offset;

                await Task.Delay(10);
            }

            // finish: hide the old one and put both back exactly where they belong
            prev.Visible = false;
            prev.Bounds = area;
            next.Bounds = area;
            prev.Dock = prevDock;
            next.Dock = nextDock;

            _animating = false;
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
                _addPlantsView = new addPlantspopup { };
                _addPlantsView.Location = new Point(160, 20);
                _addPlantsView.PlantSelected += ShowPlantsView;
                this.Controls.Add(_addPlantsView);
            }

            _addPlantsView.Show();
            _addPlantsView.BringToFront();   // this is what makes it visible
        }
        private void ShowPlantsView(PlantTypeItem plant)
        {
            int gap = 12;
            int left = 20;
            int top = 20;

            if (_plantsView == null)
            {
                _plantsView = new plantsView { Location = new Point(160, 20) };
                this.Controls.Add(_plantsView);
            }

            if (_addPlantsView != null && _addPlantsView.Visible)
            {
                left = _addPlantsView.Right + gap;   // directly to the right of the list
                top = _addPlantsView.Top;            // same top edge as the list
            }

            _plantsView.Location = new Point(left, top);
            _plantsView.SetPlant(plant);   // see below

            _plantsView.Show();
            _plantsView.BringToFront();

            _plantsView.PlantSaved += async () =>
            {
                _addPlantsView.Hide();
                _plantsView.Hide();
                await AddNewestPlantRowAsync();
            };
        }

        private void flpMyplants_Paint(object sender, PaintEventArgs e)
        {

        }
        private async Task AddNewestPlantRowAsync()
        {
            var rows = await UserPlantRepository.GetGrowingAsync();
            if (rows.Count == 0) return;

            var newest = rows[0];
            if (flpMyplants.Controls.OfType<plantsListlayout>().Any(c => c.UserPlantId == newest.UserPlantId))
                return;   // already shown

            _plantsView.PlantSaved += async () =>
            {
                _plantsView.Hide();
                await LoadMyPlantsAsync();
            };

            var item = new plantsListlayout();
            item.SetPlant(newest);
            flpMyplants.Controls.Add(item);
            flpMyplants.Controls.SetChildIndex(item, 0);
        }
        private async Task LoadMyPlantsAsync()
        {
            try
            {
                var rows = await UserPlantRepository.GetGrowingAsync();
                ApplyRows(rows);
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
            LoadConditionList(rows);
            // ...the calendar and flpMyplants code that was after GetGrowingAsync...
            LoadMyPlantsList(rows);
            LoadHarvestReminders(rows);
            if (_harvestShownDay != DateTime.Today)
            {
                var today = HarvestToday();
                if (today.Count > 0)
                {
                    _harvestShownDay = DateTime.Today;   // only mark it once something was shown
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
                _harvestPopup.TileDismissed += id =>
                {
                    if (_ready.Row?.UserPlantId == id)   // only close it if it is showing this plant
                        _ready.Visible = false;
                };
            }

            _harvestPopup.SetDay(plants);
            _harvestPopup.Location = new Point(
                (ClientSize.Width - _harvestPopup.Width) / 2,
                (ClientSize.Height - _harvestPopup.Height) / 2);
            _harvestPopup.Visible = true;
            _harvestPopup.BringToFront();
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
            ShowSection(dashBoardPanel, btnDashboard);
        }
        private async void NavButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (!_sections.TryGetValue(btn, out var section))
            {
                section = _sectionFactories[btn]();

                if (!ReferenceEquals(section, dashBoardPanel))
                {
                    section.Dock = dashBoardPanel.Dock;
                    section.Bounds = dashBoardPanel.Bounds;
                    section.Anchor = dashBoardPanel.Anchor;
                    section.Visible = false;
                    dashBoardPanel.Parent!.Controls.Add(section);
                }
                _sections[btn] = section;
            }

            ShowSection(section, btn);

            if (section is harvestLogs logs) await logs.LoadAsync();   // <- here

            if (ReferenceEquals(section, dashBoardPanel))
                await LoadMyPlantsAsync();
        }
        private void ShowWaterNotifications(List<UserPlantRow> rows)
        {
            if (_notifiedDay != DateTime.Today) { _notified.Clear(); _notifiedDay = DateTime.Today; }

            foreach (var row in rows.Where(r => r.NextWaterDate.Date <= DateTime.Today))
                if (_notified.Add(row.UserPlantId))      // false if already announced today
                    _toastQueue.Enqueue(row);

            _ = PumpToastsAsync();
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
            Point p = PointToClient(plantNotification.Parent!.PointToScreen(new Point(plantNotification.Left, plantNotification.Bottom + 4)));
            _allNotification.Location = p;
            _allNotification.Visible = true;
            _allNotification.BringToFront();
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

            _ready.SetPlant(row);
            _ready.Location = new Point((ClientSize.Width - _ready.Width) / 1 - 140,
                                        (ClientSize.Height - _ready.Height) / 2 - 40);
            _ready.Visible = true;
            _ready.BringToFront();
        }
    }
}
