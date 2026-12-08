using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class plantsGallery : UserControl
    {
        private static readonly string[] ImageExt = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        public plantsGallery()
        {
            InitializeComponent();
            DoubleBuffered = true;

            userSavedplants.AutoScroll = true;
            userSavedplants.WrapContents = true;
            userSavedplants.FlowDirection = FlowDirection.LeftToRight;

            previousPage.Cursor = Cursors.Hand;              // "<"
            newPicture.Cursor = Cursors.Hand;               // "+"
                                                            // find the "<" and "+" controls by their text, whatever they are named
            _back = ControlTree.All(this).First(c => c.Text.Trim() == "<");
            _add = ControlTree.All(this).First(c => c.Text.Trim() == "+");

            _backBase = _back.Font;
            _addBase = _add.Font;

            _back.Cursor = Cursors.Hand;
            _add.Cursor = Cursors.Hand;
            _back.Click += (s, e) => BackRequested?.Invoke();
            _add.Click += (s, e) => AddPhoto();

            Resize += (s, e) => LayoutInner();
            LayoutInner();
        }
        private static string PhotoDir(int userPlantId) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GrowSmart3", "PlantPhotos", userPlantId.ToString());
        private int _userPlantId;
        private int _loadVersion;                       // guards against stale async loads
        private Control _back = null!;                  // the "<" control
        private Control _add = null!;
        private float _scale = 1f;
        private Font _backBase = null!, _addBase = null!;
        public event Action? BackRequested;
        private const int Columns = 3;
        private void LayoutInner()
        {
            int pad = (int)(10 * _scale);
            int headerH = Math.Max(_back.Height, _add.Height) + pad * 2;

            _back.Location = new Point(pad, (headerH - _back.Height) / 2);
            _add.Location = new Point(Width - pad - _add.Width, (headerH - _add.Height) / 2);
        }

        // two tiles per row
        private void FitTiles()
        {
            int gap = Math.Max(2, (int)(4 * _scale));
            int inner = userSavedplants.ClientSize.Width - userSavedplants.Padding.Horizontal
                        - SystemInformation.VerticalScrollBarWidth;     // always reserve the scrollbar
            int w = Math.Max(40, inner / Columns - gap * 2);

            userSavedplants.SuspendLayout();
            foreach (userGallerytile t in userSavedplants.Controls.OfType<userGallerytile>())
            {
                t.Margin = new Padding(gap);
                t.Size = new Size(w, t.HeightForWidth(w));
            }
            userSavedplants.ResumeLayout(true);
        }

        // ---------- loading ----------

        public async void SetPlant(int userPlantId)
        {
            _userPlantId = userPlantId;
            int version = ++_loadVersion;
            ClearTiles();

            string dir = PhotoDir(userPlantId);
            if (!Directory.Exists(dir)) return;

            // names start with a timestamp, so descending name order = newest first
            var files = Directory.GetFiles(dir)
                .Where(f => ImageExt.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderByDescending(Path.GetFileName)
                .ToList();

            foreach (var file in files)
            {
                Bitmap? thumb = await Task.Run(() => TryLoadThumbnail(file));
                if (version != _loadVersion || IsDisposed) { thumb?.Dispose(); return; }
                if (thumb != null) AddTile(file, thumb, false);
            }
        }

        private void ClearTiles()
        {
            userSavedplants.SuspendLayout();
            foreach (Control c in userSavedplants.Controls.Cast<Control>().ToList())
            {
                userSavedplants.Controls.Remove(c);
                c.Dispose();
            }
            userSavedplants.ResumeLayout();
        }

        private void AddTile(string path, Bitmap thumb, bool atTop)
        {
            var tile = new userGallerytile();
            tile.SetPhoto(path, thumb, DateFromFile(path));
            tile.ApplyFontScale(_scale);
            userSavedplants.Controls.Add(tile);
            if (atTop) userSavedplants.Controls.SetChildIndex(tile, 0);
            FitTiles();
        }

        // ---------- adding ----------

        private async void AddPhoto()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Add photos",
                Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Multiselect = true
            };
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            try
            {
                string dir = PhotoDir(_userPlantId);
                Directory.CreateDirectory(dir);

                foreach (string src in dlg.FileNames)
                {
                    string name = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..6]}"
                                  + Path.GetExtension(src).ToLowerInvariant();
                    string dest = Path.Combine(dir, name);

                    await Task.Run(() => File.Copy(src, dest));          // save a copy of the picture
                    Bitmap? thumb = await Task.Run(() => TryLoadThumbnail(dest));
                    if (thumb != null && !IsDisposed) AddTile(dest, thumb, true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not save the photo");
            }
        }

        // ---------- helpers ----------

        // date is part of the file name (yyyyMMdd_HHmmss_...), so it survives restarts
        private static DateTime DateFromFile(string path)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            if (name.Length >= 15 &&
                DateTime.TryParseExact(name[..15], "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out var d))
                return d;
            return File.GetCreationTime(path);
        }
        public void ApplyScale(float f)
        {
            _scale = f;
            FontScale.Apply(_back, _backBase, f);
            FontScale.Apply(_add, _addBase, f);
            foreach (var t in userSavedplants.Controls.OfType<userGallerytile>())
                t.ApplyFontScale(f);
            LayoutInner();
        }
        // small copy for the tile: keeps memory low and doesn't lock the file
        private static Bitmap? TryLoadThumbnail(string path, int max = 480)
        {
            try
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var src = Image.FromStream(fs);
                float s = Math.Min(1f, (float)max / Math.Max(src.Width, src.Height));
                var bmp = new Bitmap(Math.Max(1, (int)(src.Width * s)), Math.Max(1, (int)(src.Height * s)));
                using var g = Graphics.FromImage(bmp);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(src, 0, 0, bmp.Width, bmp.Height);
                return bmp;
            }
            catch { return null; }   // not a valid image: skip it
        }
    }
}
