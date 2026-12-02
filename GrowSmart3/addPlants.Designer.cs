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
            flpPlants.Location = new Point(-39, 64);
            flpPlants.Margin = new Padding(3, 2, 3, 2);
            flpPlants.Name = "flpPlants";
            flpPlants.Size = new Size(297, 325);
            flpPlants.TabIndex = 0;
            flpPlants.Paint += flpPlants_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(3, 2);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(7, 6);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(8, 10);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(106, 23);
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
            categoryList.Location = new Point(8, 45);
            categoryList.Margin = new Padding(3, 2, 3, 2);
            categoryList.Name = "categoryList";
            categoryList.Size = new Size(210, 14);
            categoryList.TabIndex = 2;
            // 
            // all
            // 
            all.AutoSize = true;
            all.Location = new Point(3, 0);
            all.Name = "all";
            all.Size = new Size(21, 15);
            all.TabIndex = 0;
            all.Text = "All";
            // 
            // flowers
            // 
            flowers.AutoSize = true;
            flowers.Location = new Point(30, 0);
            flowers.Name = "flowers";
            flowers.Size = new Size(47, 15);
            flowers.TabIndex = 1;
            flowers.Text = "Flowers";
            // 
            // vegetables
            // 
            vegetables.AutoSize = true;
            vegetables.Location = new Point(83, 0);
            vegetables.Name = "vegetables";
            vegetables.Size = new Size(63, 15);
            vegetables.TabIndex = 2;
            vegetables.Text = "Vegetables";
            // 
            // fruits
            // 
            fruits.AutoSize = true;
            fruits.Location = new Point(152, 0);
            fruits.Name = "fruits";
            fruits.Size = new Size(36, 15);
            fruits.TabIndex = 3;
            fruits.Text = "Fruits";
            // 
            // herbs
            // 
            herbs.AutoSize = true;
            herbs.Location = new Point(3, 15);
            herbs.Name = "herbs";
            herbs.Size = new Size(38, 15);
            herbs.TabIndex = 4;
            herbs.Text = "Herbs";
            // 
            // addPlantspopup
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(categoryList);
            Controls.Add(txtSearch);
            Controls.Add(flpPlants);
            Margin = new Padding(3, 2, 3, 2);
            Name = "addPlantspopup";
            Size = new Size(218, 388);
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
