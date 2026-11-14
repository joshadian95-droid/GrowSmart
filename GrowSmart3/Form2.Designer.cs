namespace GrowSmart3
{
    partial class Form2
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            flowLayoutPanel1 = new FlowLayoutPanel();
            dashBoardPanel = new Panel();
            label1 = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            monthCalendar1 = new MonthCalendar();
            tableLayoutPanel1 = new TableLayoutPanel();
            dashBoardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(149, 451);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // dashBoardPanel
            // 
            dashBoardPanel.BackColor = Color.FromArgb(15, 61, 36);
            dashBoardPanel.BackgroundImage = (Image)resources.GetObject("dashBoardPanel.BackgroundImage");
            dashBoardPanel.BackgroundImageLayout = ImageLayout.Stretch;
            dashBoardPanel.Controls.Add(tableLayoutPanel1);
            dashBoardPanel.Controls.Add(monthCalendar1);
            dashBoardPanel.Controls.Add(flowLayoutPanel2);
            dashBoardPanel.Controls.Add(label1);
            dashBoardPanel.Location = new Point(148, 0);
            dashBoardPanel.Name = "dashBoardPanel";
            dashBoardPanel.Size = new Size(652, 451);
            dashBoardPanel.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(7, 9);
            label1.Name = "label1";
            label1.Size = new Size(112, 47);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Location = new Point(7, 59);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(383, 186);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // monthCalendar1
            // 
            monthCalendar1.BackColor = Color.DarkGreen;
            monthCalendar1.ForeColor = Color.DarkGreen;
            monthCalendar1.Location = new Point(402, 59);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76.24021F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.75979F));
            tableLayoutPanel1.Location = new Point(7, 251);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20.3208561F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 79.6791458F));
            tableLayoutPanel1.Size = new Size(383, 187);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dashBoardPanel);
            Controls.Add(flowLayoutPanel1);
            Name = "Form2";
            Text = "Form2";
            dashBoardPanel.ResumeLayout(false);
            dashBoardPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Panel dashBoardPanel;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private MonthCalendar monthCalendar1;
        private FlowLayoutPanel flowLayoutPanel2;
    }
}