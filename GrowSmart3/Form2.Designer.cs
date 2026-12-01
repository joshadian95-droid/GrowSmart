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
            btnDashboard = new Button();
            btnMyplants = new Button();
            btnHarvestlog = new Button();
            dashBoardPanel = new Panel();
            panelReminder = new Panel();
            pnlMyplants = new Panel();
            flpMyplants = new FlowLayoutPanel();
            checkedListBox1 = new CheckedListBox();
            btnNewPlant = new Button();
            panel1 = new Panel();
            monthCalendar1 = new MonthCalendar();
            label1 = new Label();
            label3 = new Label();
            flowLayoutPanel1.SuspendLayout();
            dashBoardPanel.SuspendLayout();
            pnlMyplants.SuspendLayout();
            flpMyplants.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(247, 255, 243);
            flowLayoutPanel1.Controls.Add(btnDashboard);
            flowLayoutPanel1.Controls.Add(btnMyplants);
            flowLayoutPanel1.Controls.Add(btnHarvestlog);
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(149, 450);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Location = new Point(3, 3);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(75, 23);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnMyplants
            // 
            btnMyplants.Location = new Point(3, 32);
            btnMyplants.Name = "btnMyplants";
            btnMyplants.Size = new Size(75, 23);
            btnMyplants.TabIndex = 1;
            btnMyplants.Text = "button2";
            btnMyplants.UseVisualStyleBackColor = true;
            btnMyplants.Click += btnMyplants_Click;
            // 
            // btnHarvestlog
            // 
            btnHarvestlog.Location = new Point(3, 61);
            btnHarvestlog.Name = "btnHarvestlog";
            btnHarvestlog.Size = new Size(75, 23);
            btnHarvestlog.TabIndex = 2;
            btnHarvestlog.Text = "button3";
            btnHarvestlog.UseVisualStyleBackColor = true;
            btnHarvestlog.Click += btnHarvestlog_Click;
            // 
            // dashBoardPanel
            // 
            dashBoardPanel.BackColor = Color.FromArgb(15, 61, 36);
            dashBoardPanel.BackgroundImage = (Image)resources.GetObject("dashBoardPanel.BackgroundImage");
            dashBoardPanel.BackgroundImageLayout = ImageLayout.Stretch;
            dashBoardPanel.Controls.Add(panelReminder);
            dashBoardPanel.Controls.Add(pnlMyplants);
            dashBoardPanel.Controls.Add(btnNewPlant);
            dashBoardPanel.Controls.Add(panel1);
            dashBoardPanel.Controls.Add(monthCalendar1);
            dashBoardPanel.Controls.Add(label1);
            dashBoardPanel.Dock = DockStyle.Fill;
            dashBoardPanel.Location = new Point(149, 0);
            dashBoardPanel.Name = "dashBoardPanel";
            dashBoardPanel.Size = new Size(651, 450);
            dashBoardPanel.TabIndex = 1;
            // 
            // panelReminder
            // 
            panelReminder.BackColor = Color.White;
            panelReminder.Location = new Point(7, 61);
            panelReminder.Name = "panelReminder";
            panelReminder.Size = new Size(383, 186);
            panelReminder.TabIndex = 7;
            // 
            // pnlMyplants
            // 
            pnlMyplants.Controls.Add(flpMyplants);
            pnlMyplants.Location = new Point(7, 253);
            pnlMyplants.Name = "pnlMyplants";
            pnlMyplants.Size = new Size(383, 194);
            pnlMyplants.TabIndex = 6;
            // 
            // flpMyplants
            // 
            flpMyplants.AutoScroll = true;
            flpMyplants.Controls.Add(checkedListBox1);
            flpMyplants.Controls.Add(label3);
            flpMyplants.Dock = DockStyle.Fill;
            flpMyplants.FlowDirection = FlowDirection.TopDown;
            flpMyplants.Location = new Point(0, 0);
            flpMyplants.Name = "flpMyplants";
            flpMyplants.Size = new Size(383, 194);
            flpMyplants.TabIndex = 0;
            flpMyplants.WrapContents = false;
            flpMyplants.Paint += flpMyplants_Paint;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(3, 2);
            checkedListBox1.Margin = new Padding(3, 2, 3, 2);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(8, 4);
            checkedListBox1.TabIndex = 0;
            // 
            // btnNewPlant
            // 
            btnNewPlant.Location = new Point(402, 368);
            btnNewPlant.Name = "btnNewPlant";
            btnNewPlant.Size = new Size(247, 57);
            btnNewPlant.TabIndex = 5;
            btnNewPlant.Text = "+ New Plant";
            btnNewPlant.UseVisualStyleBackColor = true;
            btnNewPlant.Click += btnNewPlant_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(402, 233);
            panel1.Name = "panel1";
            panel1.Size = new Size(247, 120);
            panel1.TabIndex = 4;
            // 
            // monthCalendar1
            // 
            monthCalendar1.BackColor = Color.DarkGreen;
            monthCalendar1.ForeColor = Color.DarkGreen;
            monthCalendar1.Location = new Point(402, 59);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 2;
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
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(3, 8);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 1;
            label3.Text = "My Plants";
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
            flowLayoutPanel1.ResumeLayout(false);
            dashBoardPanel.ResumeLayout(false);
            dashBoardPanel.PerformLayout();
            pnlMyplants.ResumeLayout(false);
            flpMyplants.ResumeLayout(false);
            flpMyplants.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Panel dashBoardPanel;
        private Label label1;
        private MonthCalendar monthCalendar1;
        private Panel panel1;
        private Button btnNewPlant;
        private Button btnDashboard;
        private Button btnMyplants;
        private Button btnHarvestlog;
        private Label label2;
        private Panel pnlMyplants;
        private FlowLayoutPanel flpMyplants;
        private CheckedListBox checkedListBox1;
        private Panel panelReminder;
        private Label label3;
    }
}