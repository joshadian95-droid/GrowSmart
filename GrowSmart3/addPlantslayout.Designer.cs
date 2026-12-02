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
            picPlant.Location = new Point(46, 10);
            picPlant.Margin = new Padding(3, 2, 3, 2);
            picPlant.Name = "picPlant";
            picPlant.Size = new Size(88, 92);
            picPlant.TabIndex = 0;
            picPlant.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(67, 104);
            lblName.Name = "lblName";
            lblName.Size = new Size(38, 15);
            lblName.TabIndex = 1;
            lblName.Text = "label1";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(67, 130);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(38, 15);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "label2";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(48, 157);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(78, 20);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "button1";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // addPlantslayout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(btnAdd);
            Controls.Add(lblCategory);
            Controls.Add(lblName);
            Controls.Add(picPlant);
            Margin = new Padding(3, 2, 3, 2);
            Name = "addPlantslayout";
            Size = new Size(181, 189);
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
