using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class userGallerytile : UserControl
    {
        public string FilePath { get; private set; } = "";

        public userGallerytile()
        {
            InitializeComponent();
            DoubleBuffered = true;
            userNewpicture.SizeMode = PictureBoxSizeMode.Zoom;
            Resize += (s, e) => LayoutInner();
            Disposed += (s, e) => userNewpicture.Image?.Dispose();
            LayoutInner();
        }
        
        public void SetPhoto(string path, Image thumbnail, DateTime date)
        {
            FilePath = path;
            userNewpicture.Image?.Dispose();
            userNewpicture.Image = thumbnail;
            saveDate.Text = date.ToString("MMM d, yyyy");
        }

        // picture fills the tile, date sits under it
        private void LayoutInner()
        {
            saveDate.AutoSize = false;
            saveDate.TextAlign = ContentAlignment.MiddleCenter;
            int h = saveDate.Font.Height + 6;
            saveDate.SetBounds(0, Math.Max(0, Height - h), Width, h);
            userNewpicture.SetBounds(2, 2, Math.Max(0, Width - 4), Math.Max(0, Height - h - 4));
        }
    }
}
