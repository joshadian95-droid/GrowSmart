namespace GrowSmart3
{
    partial class plantsInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(plantsInfo));
            plantPicture = new PictureBox();
            plantName = new Label();
            plantCategory = new Label();
            plantCondition = new Label();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            plantDate = new Label();
            label1 = new Label();
            panel2 = new Panel();
            pictureBox3 = new PictureBox();
            waterDay = new Label();
            label4 = new Label();
            panel3 = new Panel();
            pictureBox4 = new PictureBox();
            harvestDate = new Label();
            label5 = new Label();
            plantAlbum = new PictureBox();
            label2 = new Label();
            panel4 = new Panel();
            removePlants = new Label();
            ((System.ComponentModel.ISupportInitialize)plantPicture).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)plantAlbum).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // plantPicture
            // 
            plantPicture.Location = new Point(13, 13);
            plantPicture.Name = "plantPicture";
            plantPicture.Size = new Size(117, 90);
            plantPicture.TabIndex = 0;
            plantPicture.TabStop = false;
            // 
            // plantName
            // 
            plantName.Font = new Font("Segoe UI", 8F);
            plantName.ImageAlign = ContentAlignment.TopLeft;
            plantName.Location = new Point(127, 13);
            plantName.Name = "plantName";
            plantName.Size = new Size(182, 46);
            plantName.TabIndex = 2;
            plantName.Text = "label2";
            plantName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // plantCategory
            // 
            plantCategory.AutoSize = true;
            plantCategory.Font = new Font("Segoe UI", 7F);
            plantCategory.Location = new Point(127, 59);
            plantCategory.Name = "plantCategory";
            plantCategory.Size = new Size(38, 15);
            plantCategory.TabIndex = 3;
            plantCategory.Text = "label3";
            // 
            // plantCondition
            // 
            plantCondition.AutoSize = true;
            plantCondition.Location = new Point(127, 83);
            plantCondition.Name = "plantCondition";
            plantCondition.Size = new Size(50, 20);
            plantCondition.TabIndex = 4;
            plantCondition.Text = "label4";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(232, 245, 233);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(plantDate);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(21, 158);
            panel1.Name = "panel1";
            panel1.Size = new Size(278, 45);
            panel1.TabIndex = 5;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.date;
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Location = new Point(13, 9);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(28, 28);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // plantDate
            // 
            plantDate.Font = new Font("Segoe UI", 8F);
            plantDate.Location = new Point(164, 13);
            plantDate.Name = "plantDate";
            plantDate.Size = new Size(114, 25);
            plantDate.TabIndex = 1;
            plantDate.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 7F);
            label1.Location = new Point(47, 15);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 0;
            label1.Text = "Planting Date";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(232, 245, 233);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(waterDay);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(21, 223);
            panel2.Name = "panel2";
            panel2.Size = new Size(278, 45);
            panel2.TabIndex = 6;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox3.Location = new Point(13, 9);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(28, 28);
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // waterDay
            // 
            waterDay.Font = new Font("Segoe UI", 8F);
            waterDay.Location = new Point(164, 13);
            waterDay.Name = "waterDay";
            waterDay.Size = new Size(114, 25);
            waterDay.TabIndex = 1;
            waterDay.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 7F);
            label4.Location = new Point(47, 15);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 0;
            label4.Text = "Last Watered";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(232, 245, 233);
            panel3.Controls.Add(pictureBox4);
            panel3.Controls.Add(harvestDate);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(21, 286);
            panel3.Name = "panel3";
            panel3.Size = new Size(278, 45);
            panel3.TabIndex = 7;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox4.Location = new Point(13, 9);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(28, 28);
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            // 
            // harvestDate
            // 
            harvestDate.Font = new Font("Segoe UI", 8F);
            harvestDate.Location = new Point(164, 13);
            harvestDate.Name = "harvestDate";
            harvestDate.Size = new Size(114, 25);
            harvestDate.TabIndex = 1;
            harvestDate.Text = "label3";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 7F);
            label5.Location = new Point(47, 15);
            label5.Name = "label5";
            label5.Size = new Size(74, 15);
            label5.TabIndex = 0;
            label5.Text = "Harvest Date";
            // 
            // plantAlbum
            // 
            plantAlbum.BackgroundImage = Properties.Resources.gallery;
            plantAlbum.BackgroundImageLayout = ImageLayout.Stretch;
            plantAlbum.Location = new Point(21, 115);
            plantAlbum.Name = "plantAlbum";
            plantAlbum.Size = new Size(34, 32);
            plantAlbum.TabIndex = 8;
            plantAlbum.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 120);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 9;
            label2.Text = "Album";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(192, 0, 0);
            panel4.Controls.Add(removePlants);
            panel4.Location = new Point(214, 346);
            panel4.Name = "panel4";
            panel4.Size = new Size(85, 30);
            panel4.TabIndex = 10;
            // 
            // removePlants
            // 
            removePlants.AutoSize = true;
            removePlants.ForeColor = SystemColors.ControlLightLight;
            removePlants.Location = new Point(10, 5);
            removePlants.Name = "removePlants";
            removePlants.Size = new Size(63, 20);
            removePlants.TabIndex = 0;
            removePlants.Text = "Remove";
            // 
            // plantsInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 255, 243);
            Controls.Add(panel4);
            Controls.Add(label2);
            Controls.Add(plantAlbum);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(plantCondition);
            Controls.Add(plantCategory);
            Controls.Add(plantName);
            Controls.Add(plantPicture);
            Name = "plantsInfo";
            Size = new Size(321, 392);
            ((System.ComponentModel.ISupportInitialize)plantPicture).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)plantAlbum).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox plantPicture;
        private Label plantName;
        private Label plantCategory;
        private Label plantCondition;
        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox2;
        private Label plantDate;
        private Panel panel2;
        private PictureBox pictureBox3;
        private Label waterDay;
        private Label label4;
        private Panel panel3;
        private PictureBox pictureBox4;
        private Label harvestDate;
        private Label label5;
        private PictureBox plantAlbum;
        private Label label2;
        private Panel panel4;
        private Label removePlants;
    }
}
