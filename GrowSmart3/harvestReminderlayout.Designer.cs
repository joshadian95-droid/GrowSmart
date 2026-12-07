namespace GrowSmart3
{
    partial class harvestReminderlayout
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
            plantName = new Label();
            harvestDate = new Label();
            SuspendLayout();
            // 
            // plantName
            // 
            plantName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            plantName.Font = new Font("Segoe UI", 6F);
            plantName.ForeColor = SystemColors.ControlLightLight;
            plantName.Location = new Point(0, 3);
            plantName.Name = "plantName";
            plantName.Size = new Size(69, 46);
            plantName.TabIndex = 0;
            plantName.Text = "label1";
            plantName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // harvestDate
            // 
            harvestDate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            harvestDate.Font = new Font("Segoe UI", 6F);
            harvestDate.ForeColor = SystemColors.ButtonHighlight;
            harvestDate.Location = new Point(119, 6);
            harvestDate.Name = "harvestDate";
            harvestDate.Size = new Size(66, 40);
            harvestDate.TabIndex = 1;
            harvestDate.Text = "Day";
            harvestDate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // harvestReminderlayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(45, 69, 47);
            Controls.Add(harvestDate);
            Controls.Add(plantName);
            Name = "harvestReminderlayout";
            Size = new Size(191, 51);
            Load += harvestReminderlayout_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label plantName;
        private Label harvestDate;
    }
}
