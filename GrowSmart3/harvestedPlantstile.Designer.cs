namespace GrowSmart3
{
    partial class harvestedPlantstile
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
            harvestDate = new Label();
            plantName = new Label();
            harvestedQuantity = new Label();
            plantPicture = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)plantPicture).BeginInit();
            SuspendLayout();
            // 
            // harvestDate
            // 
            harvestDate.AutoSize = true;
            harvestDate.Location = new Point(17, 18);
            harvestDate.Name = "harvestDate";
            harvestDate.Size = new Size(50, 20);
            harvestDate.TabIndex = 0;
            harvestDate.Text = "label1";
            // 
            // plantName
            // 
            plantName.AutoSize = true;
            plantName.Location = new Point(313, 18);
            plantName.Name = "plantName";
            plantName.Size = new Size(50, 20);
            plantName.TabIndex = 1;
            plantName.Text = "label2";
            plantName.Click += label2_Click;
            // 
            // harvestedQuantity
            // 
            harvestedQuantity.AutoSize = true;
            harvestedQuantity.Location = new Point(573, 18);
            harvestedQuantity.Name = "harvestedQuantity";
            harvestedQuantity.Size = new Size(50, 20);
            harvestedQuantity.TabIndex = 2;
            harvestedQuantity.Text = "label3";
            harvestedQuantity.Click += label3_Click;
            // 
            // plantPicture
            // 
            plantPicture.Location = new Point(235, 3);
            plantPicture.Name = "plantPicture";
            plantPicture.Size = new Size(72, 49);
            plantPicture.TabIndex = 3;
            plantPicture.TabStop = false;
            // 
            // harvestedPlantstile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 245, 233);
            Controls.Add(plantPicture);
            Controls.Add(harvestedQuantity);
            Controls.Add(plantName);
            Controls.Add(harvestDate);
            Name = "harvestedPlantstile";
            Size = new Size(657, 55);
            ((System.ComponentModel.ISupportInitialize)plantPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label harvestDate;
        private Label plantName;
        private Label harvestedQuantity;
        private PictureBox plantPicture;
    }
}
