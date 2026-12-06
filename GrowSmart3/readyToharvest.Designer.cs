namespace GrowSmart3
{
    partial class readyToharvest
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
            label1 = new Label();
            btnMinus = new Button();
            btnPlus = new Button();
            plantPicture = new PictureBox();
            lblCount = new Label();
            btnConfirm = new Button();
            ((System.ComponentModel.ISupportInitialize)plantPicture).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(122, 10);
            label1.Name = "label1";
            label1.Size = new Size(243, 51);
            label1.TabIndex = 0;
            label1.Text = "Enter the number of harvested fruit and vegetable";
            label1.Click += label1_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.Transparent;
            btnMinus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMinus.Location = new Point(122, 64);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(27, 29);
            btnMinus.TabIndex = 1;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            // 
            // btnPlus
            // 
            btnPlus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlus.Location = new Point(178, 64);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(27, 29);
            btnPlus.TabIndex = 2;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += button2_Click;
            // 
            // plantPicture
            // 
            plantPicture.Location = new Point(3, 10);
            plantPicture.Name = "plantPicture";
            plantPicture.Size = new Size(110, 108);
            plantPicture.TabIndex = 3;
            plantPicture.TabStop = false;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(155, 68);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(17, 20);
            lblCount.TabIndex = 4;
            lblCount.Text = "1";
            // 
            // btnConfirm
            // 
            btnConfirm.Font = new Font("Segoe UI", 7F);
            btnConfirm.Location = new Point(290, 86);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(65, 32);
            btnConfirm.TabIndex = 5;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            // 
            // readyToharvest
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnConfirm);
            Controls.Add(lblCount);
            Controls.Add(plantPicture);
            Controls.Add(btnPlus);
            Controls.Add(btnMinus);
            Controls.Add(label1);
            Name = "readyToharvest";
            Size = new Size(368, 128);
            ((System.ComponentModel.ISupportInitialize)plantPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnMinus;
        private Button btnPlus;
        private PictureBox plantPicture;
        private Label lblCount;
        private Button btnConfirm;
    }
}
