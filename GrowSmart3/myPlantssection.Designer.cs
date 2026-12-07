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
            btnPlantcategories = new Button();
            lbPlantscategory = new Label();
            flpPlantslist = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(247, 255, 243);
            panel1.Controls.Add(btnPlantcategories);
            panel1.Controls.Add(lbPlantscategory);
            panel1.Controls.Add(flpPlantslist);
            panel1.Location = new Point(3, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(401, 456);
            panel1.TabIndex = 0;
            // 
            // btnPlantcategories
            // 
            btnPlantcategories.Font = new Font("Segoe UI", 7F);
            btnPlantcategories.Location = new Point(282, 22);
            btnPlantcategories.Name = "btnPlantcategories";
            btnPlantcategories.Size = new Size(77, 33);
            btnPlantcategories.TabIndex = 2;
            btnPlantcategories.Text = "Categories";
            btnPlantcategories.UseVisualStyleBackColor = true;
            // 
            // lbPlantscategory
            // 
            lbPlantscategory.AutoSize = true;
            lbPlantscategory.Font = new Font("Segoe UI", 14F);
            lbPlantscategory.Location = new Point(24, 23);
            lbPlantscategory.Name = "lbPlantscategory";
            lbPlantscategory.Size = new Size(111, 32);
            lbPlantscategory.TabIndex = 1;
            lbPlantscategory.Text = "All Plants";
            // 
            // flpPlantslist
            // 
            flpPlantslist.Location = new Point(24, 76);
            flpPlantslist.Name = "flpPlantslist";
            flpPlantslist.Size = new Size(352, 364);
            flpPlantslist.TabIndex = 0;
            // 
            // myPlantssection
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = Properties.Resources._17977aaa_690c_4bd9_a8cc_d579f9fa3330;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "myPlantssection";
            Size = new Size(744, 600);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flpPlantslist;
        private Button btnPlantcategories;
        private Label lbPlantscategory;
    }
}
