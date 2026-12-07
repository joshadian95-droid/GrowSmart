namespace GrowSmart3
{
    partial class addPlantspopup
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flpPlants = new FlowLayoutPanel();
            pictureBox2 = new PictureBox();
            txtSearch = new TextBox();
            categoryList = new FlowLayoutPanel();
            all = new Label();
            flowers = new Label();
            vegetables = new Label();
            fruits = new Label();
            herbs = new Label();
            flpPlants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            categoryList.SuspendLayout();
            SuspendLayout();
            // 
            // flpPlants
            // 
            flpPlants.Anchor = AnchorStyles.Top;
            flpPlants.AutoScroll = true;
            flpPlants.Controls.Add(pictureBox2);
            flpPlants.Location = new Point(-55, 85);
            flpPlants.Name = "flpPlants";
            flpPlants.Size = new Size(339, 433);
            flpPlants.TabIndex = 0;
            flpPlants.Paint += flpPlants_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(3, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(8, 8);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(9, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(121, 27);
            txtSearch.TabIndex = 1;
            // 
            // categoryList
            // 
            categoryList.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            categoryList.AutoScroll = true;
            categoryList.Controls.Add(all);
            categoryList.Controls.Add(flowers);
            categoryList.Controls.Add(vegetables);
            categoryList.Controls.Add(fruits);
            categoryList.Controls.Add(herbs);
            categoryList.Location = new Point(9, 61);
            categoryList.Name = "categoryList";
            categoryList.Size = new Size(219, 19);
            categoryList.TabIndex = 2;
            // 
            // all
            // 
            all.AutoSize = true;
            all.Location = new Point(3, 0);
            all.Name = "all";
            all.Size = new Size(27, 20);
            all.TabIndex = 0;
            all.Text = "All";
            // 
            // flowers
            // 
            flowers.AutoSize = true;
            flowers.Location = new Point(36, 0);
            flowers.Name = "flowers";
            flowers.Size = new Size(59, 20);
            flowers.TabIndex = 1;
            flowers.Text = "Flowers";
            // 
            // vegetables
            // 
            vegetables.AutoSize = true;
            vegetables.Location = new Point(101, 0);
            vegetables.Name = "vegetables";
            vegetables.Size = new Size(82, 20);
            vegetables.TabIndex = 2;
            vegetables.Text = "Vegetables";
            // 
            // fruits
            // 
            fruits.AutoSize = true;
            fruits.Location = new Point(3, 20);
            fruits.Name = "fruits";
            fruits.Size = new Size(44, 20);
            fruits.TabIndex = 3;
            fruits.Text = "Fruits";
            // 
            // herbs
            // 
            herbs.AutoSize = true;
            herbs.Location = new Point(53, 20);
            herbs.Name = "herbs";
            herbs.Size = new Size(48, 20);
            herbs.TabIndex = 4;
            herbs.Text = "Herbs";
            // 
            // addPlantspopup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(247, 255, 243);
            Controls.Add(categoryList);
            Controls.Add(txtSearch);
            Controls.Add(flpPlants);
            Name = "addPlantspopup";
            Size = new Size(228, 517);
            flpPlants.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            categoryList.ResumeLayout(false);
            categoryList.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpPlants;
        private PictureBox pictureBox2;
        private TextBox txtSearch;
        private FlowLayoutPanel categoryList;
        private Label all;
        private Label flowers;
        private Label vegetables;
        private Label fruits;
        private Label herbs;
    }

}
