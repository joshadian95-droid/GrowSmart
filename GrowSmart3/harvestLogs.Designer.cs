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
            button1 = new Button();
            label4 = new Label();
            plantsHarvestlist = new FlowLayoutPanel();
            panel2 = new Panel();
            totalQuantity = new Label();
            totalPlants = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(202, 219, 183);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(plantsHarvestlist);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(16, 151);
            panel1.Name = "panel1";
            panel1.Size = new Size(711, 424);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            button1.Image = Properties.Resources.akar_icons_download;
            button1.ImageAlign = ContentAlignment.TopLeft;
            button1.Location = new Point(553, 3);
            button1.Name = "button1";
            button1.Size = new Size(104, 42);
            button1.TabIndex = 3;
            button1.Text = "Export";
            button1.TextImageRelation = TextImageRelation.TextBeforeImage;
            button1.UseVisualStyleBackColor = false;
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
            plantsHarvestlist.Location = new Point(22, 104);
            plantsHarvestlist.Name = "plantsHarvestlist";
            plantsHarvestlist.Size = new Size(668, 320);
            plantsHarvestlist.TabIndex = 1;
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
            // harvestLogs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._17977aaa_690c_4bd9_a8cc_d579f9fa3330;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "harvestLogs";
            Size = new Size(744, 600);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label totalQuantity;
        private Label totalPlants;
        private Label label1;
        private Label label4;
        private FlowLayoutPanel plantsHarvestlist;
        private Button button1;
    }
}
