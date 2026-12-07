namespace GrowSmart3
{
    partial class plantsListlayout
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
            picturePlant = new PictureBox();
            plantName = new Label();
            plantCategory = new Label();
            plantingMode = new Label();
            label4 = new Label();
            waterDay = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picturePlant).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // picturePlant
            // 
            picturePlant.Location = new Point(14, 7);
            picturePlant.Margin = new Padding(3, 4, 3, 4);
            picturePlant.Name = "picturePlant";
            picturePlant.Size = new Size(74, 81);
            picturePlant.TabIndex = 0;
            picturePlant.TabStop = false;
            // 
            // plantName
            // 
            plantName.ForeColor = Color.White;
            plantName.Location = new Point(94, 6);
            plantName.Name = "plantName";
            plantName.Size = new Size(110, 48);
            plantName.TabIndex = 1;
            plantName.Text = "label1";
            plantName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // plantCategory
            // 
            plantCategory.AutoSize = true;
            plantCategory.ForeColor = Color.White;
            plantCategory.Location = new Point(94, 55);
            plantCategory.Name = "plantCategory";
            plantCategory.Size = new Size(50, 20);
            plantCategory.TabIndex = 3;
            plantCategory.Text = "label3";
            // 
            // plantingMode
            // 
            plantingMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            plantingMode.ForeColor = Color.White;
            plantingMode.Location = new Point(294, 40);
            plantingMode.Name = "plantingMode";
            plantingMode.Size = new Size(74, 48);
            plantingMode.TabIndex = 4;
            plantingMode.Text = "label2";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label4.ForeColor = Color.White;
            label4.ImageAlign = ContentAlignment.MiddleLeft;
            label4.Location = new Point(210, 20);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 5;
            label4.Text = "Water In";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // waterDay
            // 
            waterDay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            waterDay.AutoSize = true;
            waterDay.ForeColor = Color.White;
            waterDay.Location = new Point(213, 55);
            waterDay.Name = "waterDay";
            waterDay.Size = new Size(50, 20);
            waterDay.TabIndex = 6;
            waterDay.Text = "label5";
            waterDay.Click += label5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            pictureBox1.BackgroundImage = Properties.Resources.drop;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(188, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(25, 25);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // plantsListlayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 69, 47);
            Controls.Add(pictureBox1);
            Controls.Add(waterDay);
            Controls.Add(label4);
            Controls.Add(plantingMode);
            Controls.Add(plantCategory);
            Controls.Add(plantName);
            Controls.Add(picturePlant);
            Margin = new Padding(3, 4, 3, 4);
            Name = "plantsListlayout";
            Size = new Size(368, 95);
            ((System.ComponentModel.ISupportInitialize)picturePlant).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picturePlant;
        private Label plantName;
        private Label plantCategory;
        private Label plantingMode;
        private Label label4;
        private Label waterDay;
        private PictureBox pictureBox1;
    }
}
