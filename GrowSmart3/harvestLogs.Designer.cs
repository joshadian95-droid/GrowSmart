namespace GrowSmart3
{
    partial class harvestLogs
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
            harvestExport = new Button();
            label4 = new Label();
            plantsHarvestlist = new FlowLayoutPanel();
            panel2 = new Panel();
            totalQuantity = new Label();
            totalPlants = new Label();
            label1 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(202, 219, 183);
            panel1.Controls.Add(harvestExport);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(plantsHarvestlist);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(20, 104);
            panel1.Name = "panel1";
            panel1.Size = new Size(711, 424);
            panel1.TabIndex = 0;
            // 
            // harvestExport
            // 
            harvestExport.BackColor = SystemColors.ActiveCaption;
            harvestExport.BackgroundImageLayout = ImageLayout.Stretch;
            harvestExport.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            harvestExport.Image = Properties.Resources.akar_icons_download;
            harvestExport.ImageAlign = ContentAlignment.TopLeft;
            harvestExport.Location = new Point(553, 3);
            harvestExport.Name = "harvestExport";
            harvestExport.Size = new Size(104, 42);
            harvestExport.TabIndex = 3;
            harvestExport.Text = "Export";
            harvestExport.TextImageRelation = TextImageRelation.TextBeforeImage;
            harvestExport.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(22, 11);
            label4.Name = "label4";
            label4.Size = new Size(149, 28);
            label4.TabIndex = 2;
            label4.Text = "Recent Harvests";
            // 
            // plantsHarvestlist
            // 
            plantsHarvestlist.AutoScroll = true;
            plantsHarvestlist.FlowDirection = FlowDirection.TopDown;
            plantsHarvestlist.Location = new Point(22, 104);
            plantsHarvestlist.Name = "plantsHarvestlist";
            plantsHarvestlist.Size = new Size(668, 320);
            plantsHarvestlist.TabIndex = 1;
            plantsHarvestlist.WrapContents = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(247, 255, 243);
            panel2.Controls.Add(totalQuantity);
            panel2.Controls.Add(totalPlants);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(22, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(668, 34);
            panel2.TabIndex = 0;
            // 
            // totalQuantity
            // 
            totalQuantity.AutoSize = true;
            totalQuantity.Location = new Point(546, 7);
            totalQuantity.Name = "totalQuantity";
            totalQuantity.Size = new Size(79, 20);
            totalQuantity.TabIndex = 2;
            totalQuantity.Text = "QUANTITY";
            // 
            // totalPlants
            // 
            totalPlants.AutoSize = true;
            totalPlants.Location = new Point(309, 7);
            totalPlants.Name = "totalPlants";
            totalPlants.Size = new Size(53, 20);
            totalPlants.TabIndex = 1;
            totalPlants.Text = "PLANT";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 7);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "DATE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(244, 255, 233);
            label2.Location = new Point(42, 32);
            label2.Name = "label2";
            label2.Size = new Size(227, 47);
            label2.TabIndex = 1;
            label2.Text = "Harvest Logs";
            // 
            // harvestLogs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._17977aaa_690c_4bd9_a8cc_d579f9fa3330;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(label2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "harvestLogs";
            Size = new Size(744, 600);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label totalQuantity;
        private Label totalPlants;
        private Label label1;
        private Label label4;
        private FlowLayoutPanel plantsHarvestlist;
        private Button harvestExport;
        private Label label2;
    }
}
