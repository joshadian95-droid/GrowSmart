namespace GrowSmart3
{
    partial class allPlantslayout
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
            plantPicture = new PictureBox();
            plantName = new Label();
            plantCategory = new Label();
            plantCondition = new Label();
            waterDay = new Label();
            plantLocation = new Label();
            ((System.ComponentModel.ISupportInitialize)plantPicture).BeginInit();
            SuspendLayout();
            // 
            // plantPicture
            // 
            plantPicture.Location = new Point(3, 3);
            plantPicture.Name = "plantPicture";
            plantPicture.Size = new Size(91, 92);
            plantPicture.TabIndex = 0;
            plantPicture.TabStop = false;
            // 
            // plantName
            // 
            plantName.Font = new Font("Segoe UI", 7F);
            plantName.ForeColor = Color.Black;
            plantName.Location = new Point(100, 12);
            plantName.Name = "plantName";
            plantName.Size = new Size(90, 49);
            plantName.TabIndex = 1;
            plantName.Text = "label1";
            plantName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // plantCategory
            // 
            plantCategory.AutoSize = true;
            plantCategory.Font = new Font("Segoe UI", 8F);
            plantCategory.ForeColor = Color.Black;
            plantCategory.Location = new Point(100, 61);
            plantCategory.Name = "plantCategory";
            plantCategory.Size = new Size(45, 19);
            plantCategory.TabIndex = 2;
            plantCategory.Text = "label1";
            // 
            // plantCondition
            // 
            plantCondition.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            plantCondition.AutoSize = true;
            plantCondition.ForeColor = Color.Black;
            plantCondition.Location = new Point(196, 20);
            plantCondition.Name = "plantCondition";
            plantCondition.Size = new Size(50, 20);
            plantCondition.TabIndex = 3;
            plantCondition.Text = "label1";
            // 
            // waterDay
            // 
            waterDay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            waterDay.Font = new Font("Segoe UI", 6F);
            waterDay.ForeColor = Color.Black;
            waterDay.Location = new Point(196, 65);
            waterDay.Name = "waterDay";
            waterDay.Size = new Size(56, 12);
            waterDay.TabIndex = 4;
            waterDay.Text = "label1";
            waterDay.TextAlign = ContentAlignment.TopCenter;
            // 
            // plantLocation
            // 
            plantLocation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            plantLocation.Font = new Font("Segoe UI", 6F);
            plantLocation.ForeColor = Color.Black;
            plantLocation.Location = new Point(258, 27);
            plantLocation.Name = "plantLocation";
            plantLocation.Size = new Size(57, 50);
            plantLocation.TabIndex = 5;
            plantLocation.Text = "label2";
            plantLocation.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // allPlantslayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(203, 221, 201);
            Controls.Add(plantLocation);
            Controls.Add(waterDay);
            Controls.Add(plantCondition);
            Controls.Add(plantCategory);
            Controls.Add(plantName);
            Controls.Add(plantPicture);
            Name = "allPlantslayout";
            Size = new Size(320, 99);
            Load += allPlantslayout_Load;
            ((System.ComponentModel.ISupportInitialize)plantPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox plantPicture;
        private Label plantName;
        private Label plantCategory;
        private Label plantCondition;
        private Label waterDay;
        private Label plantLocation;
    }
}
