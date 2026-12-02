namespace GrowSmart3
{
    partial class myPlantssection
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
            panel1 = new Panel();
            flpPlantslist = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(247, 255, 243);
            panel1.Controls.Add(flpPlantslist);
            panel1.Location = new Point(3, 95);
            panel1.Name = "panel1";
            panel1.Size = new Size(401, 456);
            panel1.TabIndex = 0;
            // 
            // flpPlantslist
            // 
            flpPlantslist.Location = new Point(3, 76);
            flpPlantslist.Name = "flpPlantslist";
            flpPlantslist.Size = new Size(395, 360);
            flpPlantslist.TabIndex = 0;
            // 
            // myPlantssection
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(panel1);
            Name = "myPlantssection";
            Size = new Size(744, 600);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flpPlantslist;
    }
}
