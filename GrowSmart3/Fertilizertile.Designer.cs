namespace GrowSmart3
{
    partial class Fertilizertile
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
            fertilizeName = new Label();
            fertilizePrice = new Label();
            SuspendLayout();
            // 
            // fertilizeName
            // 
            fertilizeName.AutoSize = true;
            fertilizeName.ForeColor = SystemColors.ControlLightLight;
            fertilizeName.Location = new Point(3, 0);
            fertilizeName.Name = "fertilizeName";
            fertilizeName.Size = new Size(50, 20);
            fertilizeName.TabIndex = 0;
            fertilizeName.Text = "label1";
            // 
            // fertilizePrice
            // 
            fertilizePrice.AutoSize = true;
            fertilizePrice.ForeColor = SystemColors.ControlLightLight;
            fertilizePrice.Location = new Point(176, 0);
            fertilizePrice.Name = "fertilizePrice";
            fertilizePrice.Size = new Size(50, 20);
            fertilizePrice.TabIndex = 1;
            fertilizePrice.Text = "label2";
            // 
            // Fertilizertile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(fertilizePrice);
            Controls.Add(fertilizeName);
            Name = "Fertilizertile";
            Size = new Size(226, 26);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label fertilizeName;
        private Label fertilizePrice;
    }
}
