using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class readyToharvest : UserControl
    {
        private int _count = 1;
        public UserPlantRow? Row { get; private set; }
        public event Action<UserPlantRow, int>? Confirmed;   // plant, number harvested
        public readyToharvest()
        {
            InitializeComponent();
            btnMinus.Click += (s, e) => SetCount(_count - 1);
            btnPlus.Click += (s, e) => SetCount(_count + 1);
            Disposed += (s, e) => plantPicture.Image?.Dispose();
            btnConfirm.Click += (s, e) => Confirm();

        }
        public void SetPlant(UserPlantRow row)
        {
            Row = row;
            SetCount(1);
            _ = PlantPictures.ApplyAsync(plantPicture, row);   // letter first, then the real picture
        }

        private void SetCount(int n)
        {
            _count = Math.Max(1, n);
            lblCount.Text = _count.ToString();
        }
        private void button2_Click(object sender, EventArgs e) 
        { 

        }
        public void Confirm() { if (Row != null) Confirmed?.Invoke(Row, _count); }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
