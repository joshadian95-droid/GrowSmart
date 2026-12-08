using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class Fertilizertile : UserControl
    {
        public static readonly CultureInfo Peso = new("en-PH");
        public string FertilizerName { get; private set; } = "";
        public decimal Price { get; private set; }
        public Fertilizertile()
        {
            InitializeComponent();

        }
        public void SetFertilizer(string name, decimal price)
        {
            FertilizerName = name;
            Price = price;
            fertilizeName.Text = name;
            fertilizePrice.Text = price.ToString("C", Peso);
        }
    }
}
