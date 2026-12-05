namespace GrowSmart3
{
    partial class harvestPlantstile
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
            pictureBox1 = new PictureBox();
            plantName = new Label();
            plantLocation = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(126, 102);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // plantName
            // 
            plantName.ForeColor = SystemColors.ButtonHighlight;
            plantName.Location = new Point(3, 108);
            plantName.Name = "plantName";
            plantName.Size = new Size(131, 56);
            plantName.TabIndex = 1;
            plantName.Text = "label1";
            plantName.TextAlign = ContentAlignment.TopCenter;
            // 
            // plantLocation
            // 
            plantLocation.ForeColor = SystemColors.ButtonHighlight;
            plantLocation.Location = new Point(3, 164);
            plantLocation.Name = "plantLocation";
            plantLocation.Size = new Size(126, 43);
            plantLocation.TabIndex = 2;
            plantLocation.Text = "label2";
            plantLocation.TextAlign = ContentAlignment.TopCenter;
            // 
            // harvestPlantstile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 130, 55);
            Controls.Add(plantLocation);
            Controls.Add(plantName);
            Controls.Add(pictureBox1);
            Name = "harvestPlantstile";
            Size = new Size(134, 224);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label plantName;
        private Label plantLocation;
    }
}
