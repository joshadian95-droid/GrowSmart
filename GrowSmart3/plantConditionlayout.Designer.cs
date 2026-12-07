namespace GrowSmart3
{
    partial class plantConditionlayout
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
            lblRotting = new Label();
            lblHealthy = new Label();
            statusPill = new Panel();
            SuspendLayout();
            // 
            // plantName
            // 
            plantName.Font = new Font("Segoe UI", 7F);
            plantName.ForeColor = Color.White;
            plantName.Location = new Point(3, 7);
            plantName.Name = "plantName";
            plantName.Size = new Size(97, 44);
            plantName.TabIndex = 0;
            plantName.Text = "label1";
            plantName.TextAlign = ContentAlignment.MiddleLeft;
            plantName.Click += plantName_Click;
            // 
            // lblRotting
            // 
            lblRotting.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRotting.AutoSize = true;
            lblRotting.Font = new Font("Segoe UI", 7F);
            lblRotting.ForeColor = Color.White;
            lblRotting.Location = new Point(160, 19);
            lblRotting.Name = "lblRotting";
            lblRotting.Size = new Size(46, 15);
            lblRotting.TabIndex = 2;
            lblRotting.Text = "Rotting";
            // 
            // lblHealthy
            // 
            lblHealthy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHealthy.AutoSize = true;
            lblHealthy.Font = new Font("Segoe UI", 7F);
            lblHealthy.ForeColor = Color.White;
            lblHealthy.Location = new Point(106, 19);
            lblHealthy.Name = "lblHealthy";
            lblHealthy.Size = new Size(48, 15);
            lblHealthy.TabIndex = 3;
            lblHealthy.Text = "Healthy";
            // 
            // statusPill
            // 
            statusPill.BackColor = SystemColors.ActiveCaptionText;
            statusPill.Location = new Point(106, 38);
            statusPill.Margin = new Padding(3, 4, 3, 4);
            statusPill.Name = "statusPill";
            statusPill.Size = new Size(46, 8);
            statusPill.TabIndex = 4;
            // 
            // plantConditionlayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 61, 36);
            Controls.Add(statusPill);
            Controls.Add(lblHealthy);
            Controls.Add(lblRotting);
            Controls.Add(plantName);
            Margin = new Padding(3, 4, 3, 4);
            Name = "plantConditionlayout";
            Size = new Size(211, 71);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label plantName;
        private Label lblRotting;
        private Label lblHealthy;
        private Panel statusPill;
    }
}
