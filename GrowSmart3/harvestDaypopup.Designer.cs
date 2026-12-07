namespace GrowSmart3
{
    partial class harvestDaypopup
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
            plantsHarvestlist = new FlowLayoutPanel();
            panel1 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // plantsHarvestlist
            // 
            plantsHarvestlist.BackColor = Color.FromArgb(247, 255, 243);
            plantsHarvestlist.Location = new Point(12, 14);
            plantsHarvestlist.Name = "plantsHarvestlist";
            plantsHarvestlist.Size = new Size(423, 256);
            plantsHarvestlist.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(244, 255, 233);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(159, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(136, 37);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label1.Location = new Point(6, 8);
            label1.Name = "label1";
            label1.Size = new Size(128, 19);
            label1.TabIndex = 0;
            label1.Text = "Ready To Harvest";
            // 
            // harvestDaypopup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(150, 202, 137);
            Controls.Add(panel1);
            Controls.Add(plantsHarvestlist);
            Name = "harvestDaypopup";
            Size = new Size(449, 285);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel plantsHarvestlist;
        private Panel panel1;
        private Label label1;
    }
}
