namespace GrowSmart3
{
    partial class addPlantslayout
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
            picPlant = new PictureBox();
            lblName = new Label();
            lblCategory = new Label();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)picPlant).BeginInit();
            SuspendLayout();
            // 
            // picPlant
            // 
            picPlant.Location = new Point(53, 13);
            picPlant.Name = "picPlant";
            picPlant.Size = new Size(101, 123);
            picPlant.TabIndex = 0;
            picPlant.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(77, 139);
            lblName.Name = "lblName";
            lblName.Size = new Size(50, 20);
            lblName.TabIndex = 1;
            lblName.Text = "label1";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(77, 173);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(50, 20);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "label2";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(5, 61, 36);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(55, 209);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(89, 27);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // addPlantslayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 245, 233);
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnAdd);
            Controls.Add(lblCategory);
            Controls.Add(lblName);
            Controls.Add(picPlant);
            Name = "addPlantslayout";
            Size = new Size(205, 250);
            ((System.ComponentModel.ISupportInitialize)picPlant).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPlant;
        private Label lblName;
        private Label lblCategory;
        private Button btnAdd;
    }
}
