namespace GrowSmart3
{
    partial class popupNotiflayout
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
            plantName = new Label();
            lblMessage = new Label();
            SuspendLayout();
            // 
            // plantName
            // 
            plantName.Font = new Font("Segoe UI", 7F);
            plantName.Location = new Point(3, 7);
            plantName.Name = "plantName";
            plantName.Size = new Size(95, 58);
            plantName.TabIndex = 0;
            plantName.Text = "label1";
            plantName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 7F);
            lblMessage.Location = new Point(113, 26);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(116, 20);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Need water";
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // popupNotiflayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(203, 221, 201);
            Controls.Add(lblMessage);
            Controls.Add(plantName);
            Name = "popupNotiflayout";
            Size = new Size(229, 70);
            ResumeLayout(false);
        }

        #endregion

        private Label plantName;
        private Label lblMessage;
    }
}
