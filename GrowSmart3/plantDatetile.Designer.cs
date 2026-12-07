namespace GrowSmart3
{
    partial class plantDatetile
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
            lblDay = new Label();
            plantPicture = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)plantPicture).BeginInit();
            SuspendLayout();
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.Location = new Point(33, 0);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(17, 20);
            lblDay.TabIndex = 0;
            lblDay.Text = "1";
            // 
            // plantPicture
            // 
            plantPicture.BackgroundImageLayout = ImageLayout.Center;
            plantPicture.Location = new Point(13, 23);
            plantPicture.Name = "plantPicture";
            plantPicture.Size = new Size(47, 44);
            plantPicture.TabIndex = 1;
            plantPicture.TabStop = false;
            // 
            // plantDatetile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(plantPicture);
            Controls.Add(lblDay);
            Name = "plantDatetile";
            Size = new Size(79, 87);
            ((System.ComponentModel.ISupportInitialize)plantPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDay;
        private PictureBox plantPicture;
    }
}
