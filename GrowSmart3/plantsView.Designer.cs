namespace GrowSmart3
{
    partial class plantsView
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
            components = new System.ComponentModel.Container();
            plantPicture = new PictureBox();
            plantName = new Label();
            plantCategory = new Label();
            expectedHarvest = new Label();
            potNumber = new Label();
            plotName = new Label();
            newPlants = new Button();
            plot1ToolStripMenuItem = new ToolStripMenuItem();
            plotList = new ContextMenuStrip(components);
            toolStripTextBox1 = new ToolStripTextBox();
            plot1ToolStripMenuItem1 = new ToolStripMenuItem();
            selectedGuide = new Panel();
            ((System.ComponentModel.ISupportInitialize)plantPicture).BeginInit();
            plotList.SuspendLayout();
            SuspendLayout();
            // 
            // plantPicture
            // 
            plantPicture.Location = new Point(12, 13);
            plantPicture.Name = "plantPicture";
            plantPicture.Size = new Size(100, 88);
            plantPicture.TabIndex = 0;
            plantPicture.TabStop = false;
            // 
            // plantName
            // 
            plantName.Location = new Point(118, 13);
            plantName.Name = "plantName";
            plantName.Size = new Size(130, 36);
            plantName.TabIndex = 1;
            plantName.Text = "label1";
            // 
            // plantCategory
            // 
            plantCategory.AutoSize = true;
            plantCategory.Location = new Point(118, 49);
            plantCategory.Name = "plantCategory";
            plantCategory.Size = new Size(38, 15);
            plantCategory.TabIndex = 2;
            plantCategory.Text = "label1";
            plantCategory.Click += plantCategory_Click;
            // 
            // expectedHarvest
            // 
            expectedHarvest.AutoSize = true;
            expectedHarvest.Location = new Point(118, 86);
            expectedHarvest.Name = "expectedHarvest";
            expectedHarvest.Size = new Size(38, 15);
            expectedHarvest.TabIndex = 3;
            expectedHarvest.Text = "label1";
            // 
            // potNumber
            // 
            potNumber.AutoSize = true;
            potNumber.Cursor = Cursors.Hand;
            potNumber.Location = new Point(12, 113);
            potNumber.Name = "potNumber";
            potNumber.Size = new Size(34, 15);
            potNumber.TabIndex = 4;
            potNumber.Text = "Pot 1";
            // 
            // plotName
            // 
            plotName.AutoSize = true;
            plotName.Cursor = Cursors.Hand;
            plotName.Location = new Point(65, 113);
            plotName.Name = "plotName";
            plotName.Size = new Size(38, 15);
            plotName.TabIndex = 5;
            plotName.Text = "label1";
            plotName.Click += plotName_Click;
            // 
            // newPlants
            // 
            newPlants.Location = new Point(178, 145);
            newPlants.Name = "newPlants";
            newPlants.Size = new Size(75, 23);
            newPlants.TabIndex = 6;
            newPlants.Text = "Add";
            newPlants.UseVisualStyleBackColor = true;
            newPlants.Click += newPlants_Click;
            // 
            // plot1ToolStripMenuItem
            // 
            plot1ToolStripMenuItem.Name = "plot1ToolStripMenuItem";
            plot1ToolStripMenuItem.Size = new Size(180, 22);
            plot1ToolStripMenuItem.Text = "Plot 1";
            // 
            // plotList
            // 
            plotList.ImageScalingSize = new Size(20, 20);
            plotList.Items.AddRange(new ToolStripItem[] { toolStripTextBox1, plot1ToolStripMenuItem1 });
            plotList.Name = "plotList";
            plotList.Size = new Size(161, 51);
            plotList.ItemClicked += plotList_ItemClicked_1;
            // 
            // toolStripTextBox1
            // 
            toolStripTextBox1.Name = "toolStripTextBox1";
            toolStripTextBox1.Size = new Size(100, 23);
            // 
            // plot1ToolStripMenuItem1
            // 
            plot1ToolStripMenuItem1.Name = "plot1ToolStripMenuItem1";
            plot1ToolStripMenuItem1.Size = new Size(160, 22);
            plot1ToolStripMenuItem1.Text = "Plot 1";
            // 
            // selectedGuide
            // 
            selectedGuide.BackColor = Color.FromArgb(45, 69, 47);
            selectedGuide.Location = new Point(12, 131);
            selectedGuide.Name = "selectedGuide";
            selectedGuide.Size = new Size(34, 10);
            selectedGuide.TabIndex = 7;
            // 
            // plantsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(selectedGuide);
            Controls.Add(newPlants);
            Controls.Add(plotName);
            Controls.Add(potNumber);
            Controls.Add(expectedHarvest);
            Controls.Add(plantCategory);
            Controls.Add(plantName);
            Controls.Add(plantPicture);
            Name = "plantsView";
            Size = new Size(265, 180);
            ((System.ComponentModel.ISupportInitialize)plantPicture).EndInit();
            plotList.ResumeLayout(false);
            plotList.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox plantPicture;
        private Label plantName;
        private Label plantCategory;
        private Label expectedHarvest;
        private Label potNumber;
        private Label plotName;
        private Button newPlants;
        private ToolStripMenuItem plot1ToolStripMenuItem;
        private ContextMenuStrip plotList;
        private ToolStripTextBox toolStripTextBox1;
        private ToolStripMenuItem plot1ToolStripMenuItem1;
        private Panel selectedGuide;
    }
}
