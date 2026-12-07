namespace GrowSmart3
{
    partial class plantsGallery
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
            userSavedplants = new FlowLayoutPanel();
            previousPage = new Label();
            newPicture = new Label();
            SuspendLayout();
            // 
            // userSavedplants
            // 
            userSavedplants.Location = new Point(3, 50);
            userSavedplants.Name = "userSavedplants";
            userSavedplants.Padding = new Padding(2);
            userSavedplants.Size = new Size(315, 309);
            userSavedplants.TabIndex = 0;
            // 
            // previousPage
            // 
            previousPage.AutoSize = true;
            previousPage.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            previousPage.Location = new Point(14, 8);
            previousPage.Name = "previousPage";
            previousPage.Size = new Size(26, 28);
            previousPage.TabIndex = 1;
            previousPage.Text = "<";
            previousPage.TextAlign = ContentAlignment.TopCenter;
            // 
            // newPicture
            // 
            newPicture.AutoSize = true;
            newPicture.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            newPicture.Location = new Point(279, 8);
            newPicture.Name = "newPicture";
            newPicture.Size = new Size(26, 28);
            newPicture.TabIndex = 2;
            newPicture.Text = "+";
            // 
            // plantsGallery
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 255, 243);
            Controls.Add(newPicture);
            Controls.Add(previousPage);
            Controls.Add(userSavedplants);
            Name = "plantsGallery";
            Size = new Size(321, 362);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel userSavedplants;
        private Label previousPage;
        private Label newPicture;
    }
}
