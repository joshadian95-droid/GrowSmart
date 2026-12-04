namespace GrowSmart3
{
    partial class plantsCategorylist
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
            plantsCategory = new FlowLayoutPanel();
            categoryName = new Label();
            plantsCategory.SuspendLayout();
            SuspendLayout();
            // 
            // plantsCategory
            // 
            plantsCategory.AutoScroll = true;
            plantsCategory.BackColor = Color.Transparent;
            plantsCategory.Controls.Add(categoryName);
            plantsCategory.FlowDirection = FlowDirection.TopDown;
            plantsCategory.Location = new Point(3, 3);
            plantsCategory.Name = "plantsCategory";
            plantsCategory.Size = new Size(115, 142);
            plantsCategory.TabIndex = 0;
            // 
            // categoryName
            // 
            categoryName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            categoryName.AutoSize = true;
            categoryName.BackColor = Color.Green;
            categoryName.ForeColor = SystemColors.ButtonHighlight;
            categoryName.Location = new Point(3, 0);
            categoryName.Name = "categoryName";
            categoryName.Size = new Size(50, 20);
            categoryName.TabIndex = 0;
            categoryName.Text = "label1";
            categoryName.TextAlign = ContentAlignment.TopCenter;
            // 
            // plantsCategorylist
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            Controls.Add(plantsCategory);
            Name = "plantsCategorylist";
            Size = new Size(121, 145);
            plantsCategory.ResumeLayout(false);
            plantsCategory.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel plantsCategory;
        private Label categoryName;
    }
}
