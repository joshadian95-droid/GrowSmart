namespace GrowSmart3
{
    partial class userGallerytile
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
            userNewpicture = new PictureBox();
            saveDate = new Label();
            ((System.ComponentModel.ISupportInitialize)userNewpicture).BeginInit();
            SuspendLayout();
            // 
            // userNewpicture
            // 
            userNewpicture.Location = new Point(3, 3);
            userNewpicture.Name = "userNewpicture";
            userNewpicture.Size = new Size(149, 128);
            userNewpicture.TabIndex = 0;
            userNewpicture.TabStop = false;
            // 
            // saveDate
            // 
            saveDate.AutoSize = true;
            saveDate.Font = new Font("Segoe UI", 8F);
            saveDate.Location = new Point(54, 143);
            saveDate.Name = "saveDate";
            saveDate.Size = new Size(45, 19);
            saveDate.TabIndex = 1;
            saveDate.Text = "label1";
            // 
            // userGallerytile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(saveDate);
            Controls.Add(userNewpicture);
            Name = "userGallerytile";
            Size = new Size(155, 173);
            ((System.ComponentModel.ISupportInitialize)userNewpicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox userNewpicture;
        private Label saveDate;
    }
}
