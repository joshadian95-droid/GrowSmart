using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GrowSmart3

{
    public partial class plantsView : UserControl
    {
        public bool ImageRequested { get; private set; }
        public plantsView()

        {
            InitializeComponent();
            SetupGuide();
            potNumber.Click += (s, e) => ChoosePot();
            ChoosePot();                      // starts on Pot
            MoveGuide(potNumber, animate: false);   // place the guide without sliding
        }
        private string? _plotChoice;   // "Pot" or a plot name
        public event Action? PlantSaved;
        private PlantTypeItem? _plant;
        private PlantingMode _mode = PlantingMode.Pot;
        private async void plotName_Click(object sender, EventArgs e)
        {
            await BuildPlotMenuAsync();
            plotList.Show(plotName, new Point(0, plotName.Height));
        }

        public void SetPlant(PlantTypeItem plant)
        {
            _plant = plant;
            string commonName = CleanName(plant.CommonName);
            plantName.Text = commonName;
            plantCategory.Text = string.IsNullOrWhiteSpace(plant.Category) ? "" : char.ToUpper(plant.Category[0]) + plant.Category[1..];


            DateTime planting = DateTime.Today;   // or the planting date picker's value
            DateTime earliest = planting.AddDays(plant.DaysMin);
            DateTime latest = planting.AddDays(plant.DaysMax);

            string from = plant.MaturityFrom == "transplant" ? "from transplanting" : "from seed";
            _ = PlantPictures.ApplyAsync(plantPicture, plant);
            expectedHarvest.Text = plant.DaysMin == plant.DaysMax
                ? $"Expected harvest:\n{earliest:MMM d, yyyy} ({from})"
                : $"Expected harvest:\n{earliest:MMM d} to {latest:MMM d, yyyy}";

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

        private Image MakeInitialImage(string name)
        {
            int w = Math.Max(plantPicture.Width, 60);
            int h = Math.Max(plantPicture.Height, 60);
            string letter = string.IsNullOrWhiteSpace(name) ? "?" : name.Trim()[0].ToString().ToUpper();

            var bmp = new Bitmap(w, h);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.FromArgb(88, 130, 105));
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            using var font = new Font("Segoe UI", h * 0.4f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(letter, font, Brushes.White, new RectangleF(0, 0, w, h), format);
            return bmp;
        }

        public async Task LoadImageAsync()
        {
            if (ImageRequested) return;
            ImageRequested = true;

            try
            {
                // Put your existing image loading here (the PlantImageService call you already use).
                // It must produce an Image, or null when no picture exists.
                Image? img = null;   // <-- replace null with your existing call

                if (img != null)
                {
                    var old = plantName.Image;
                    plantName.Image = img;
                    old?.Dispose();
                }
                // if img is null, the letter placeholder simply stays
            }
            catch
            {
                // keep the letter placeholder
            }
        }
        public static async Task ApplyAsync(PictureBox box, PlantTypeItem plant)
        {
            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.Image?.Dispose();
            box.Image = PlantImageService.MakeInitialImage(plant.CommonName);

            var img = await PlantImageService.GetImageAsync(plant);
            if (img == null) return;
            if (box.IsDisposed) { img.Dispose(); return; }

            var old = box.Image;
            box.Image = img;
            old?.Dispose();
        }
        private async void plotList_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {
            await BuildPlotMenuAsync();
            plotList.Show(plotName, new Point(0, plotName.Height));
        }

        private async Task RefreshPotLabelAsync()
        {
            int next = await UserPlantRepository.GetNextPotNumberAsync();
            potNumber.Text = $"Pot {next}";               // shows the pot the next plant will go into

            if (_mode == PlantingMode.Pot)
                MoveGuide(potNumber, animate: false);     // keep the underline matching the new width
        }
        private async void ChoosePot()
        {
            _mode = PlantingMode.Pot;
            _plotChoice = "Pot";                          // marker only, the real name is built when saving
            MoveGuide(potNumber);
            await RefreshPotLabelAsync();    // your screenshot uses potNumber for the Pot label, so keep that name
        }

        private void ChoosePlot(string name)
        {
            _mode = PlantingMode.Plot;
            _plotChoice = name;
            plotName.Text = name;
            MoveGuide(plotName);
        }
        private async void newPlants_Click(object sender, EventArgs e)
        {
            if (_plant == null) return;

            try
            {
                string location;
                if (_mode == PlantingMode.Pot)
                {
                    int next = await UserPlantRepository.GetNextPotNumberAsync();   // read again right before saving
                    location = $"Pot {next}";
                }
                else
                {
                    location = _plotChoice ?? "Plot 1";
                }

                string? nickname = null;
                int quantity = 1;
                DateTime plantingDate = DateTime.Today;
                int waterEveryDays = 1;

                await UserPlantRepository.AddAsync(_plant.PlantTypeId, nickname, quantity, location, plantingDate, waterEveryDays);

                if (_mode == PlantingMode.Pot)
                    await RefreshPotLabelAsync();         // Pot 2 -> Pot 3 for the next plant

                PlantSaved?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not save the plant");
            }
        }
        // null = nothing chosen, "Pot", or a plot name
        private ToolStripTextBox? _txtNewPlot;

        private async Task BuildPlotMenuAsync()
        {
            var names = await UserPlantRepository.GetPlotNamesAsync();
            plotList.Items.Clear();

            foreach (string name in names)
            {
                string plot = name;   // copy for the lambda
                var item = new ToolStripMenuItem(plot);
                item.Click += (s, e) => ChoosePlot(plot);
                plotList.Items.Add(item);
            }

            plotList.Items.Add(new ToolStripSeparator());
            plotList.Items.Add(new ToolStripLabel("New plot name:"));

            _txtNewPlot = new ToolStripTextBox { AutoSize = false, Width = 140, MaxLength = 40 };
            _txtNewPlot.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;          // no beep
                await AddPlotFromTextAsync();
            };
            plotList.Items.Add(_txtNewPlot);

            var add = new ToolStripMenuItem("+ Add plot");
            add.Click += async (s, e) => await AddPlotFromTextAsync();
            plotList.Items.Add(add);
        }

        private async Task AddPlotFromTextAsync()
        {
            string name = _txtNewPlot?.Text.Trim() ?? "";
            if (name.Length == 0) return;

            // keep every plot starting with "Plot", so numbering and queries still work
            if (!name.StartsWith("Plot", StringComparison.OrdinalIgnoreCase))
                name = "Plot " + name;

            try
            {
                await UserPlantRepository.AddPlotAsync(name);
                ChoosePlot(name);
                plotList.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not add the plot");
            }
        }

        private readonly System.Windows.Forms.Timer _guideTimer = new() { Interval = 15 };
        private Rectangle _guideTarget;

        private void SetupGuide()
        {
            _guideTimer.Tick += (s, e) =>
            {
                selectedGuide.SetBounds(
                    selectedGuide.Left + Step(selectedGuide.Left, _guideTarget.X),
                    selectedGuide.Top + Step(selectedGuide.Top, _guideTarget.Y),
                    selectedGuide.Width + Step(selectedGuide.Width, _guideTarget.Width),
                    selectedGuide.Height);

                if (selectedGuide.Left == _guideTarget.X && selectedGuide.Top == _guideTarget.Y
                    && selectedGuide.Width == _guideTarget.Width)
                    _guideTimer.Stop();
            };
            Disposed += (s, e) => _guideTimer.Dispose();
        }

        // Moves a quarter of the remaining distance each tick, so it eases out
        private static int Step(int current, int target)
        {
            int diff = target - current;
            if (Math.Abs(diff) <= 1) return diff;
            int step = (int)Math.Round(diff * 0.25);
            return step == 0 ? Math.Sign(diff) : step;
        }
        private void MoveGuide(Control target, bool animate = true)
        {
            _guideTarget = new Rectangle(target.Left, target.Bottom + 2, target.Width, selectedGuide.Height);
            selectedGuide.BringToFront();

            if (!animate)
            {
                selectedGuide.SetBounds(_guideTarget.X, _guideTarget.Y, _guideTarget.Width, _guideTarget.Height);
                return;
            }
            _guideTimer.Start();
        }

        private void plantCategory_Click(object sender, EventArgs e)
        {

        }
    }
}
