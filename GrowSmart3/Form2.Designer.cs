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
            panel2 = new Panel();
            flpCondition = new FlowLayoutPanel();
            flpHarvestreminder = new FlowLayoutPanel();
            label5 = new Label();
            label2 = new Label();
            pnlMyplants = new Panel();
            flpMyplants = new FlowLayoutPanel();
            checkedListBox1 = new CheckedListBox();
            btnNewPlant = new Button();
            panel1 = new Panel();
            monthCalendar1 = new MonthCalendar();
            label1 = new Label();
            label3 = new Label();
            plantNotification = new PictureBox();
            flowLayoutPanel1.SuspendLayout();
            dashBoardPanel.SuspendLayout();
            panelReminder.SuspendLayout();
            panel2.SuspendLayout();
            flpHarvestreminder.SuspendLayout();
            pnlMyplants.SuspendLayout();
            flpMyplants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)plantNotification).BeginInit();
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
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(170, 600);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Location = new Point(3, 4);
            btnDashboard.Margin = new Padding(3, 4, 3, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(86, 31);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnMyplants
            // 
            btnMyplants.Location = new Point(3, 43);
            btnMyplants.Margin = new Padding(3, 4, 3, 4);
            btnMyplants.Name = "btnMyplants";
            btnMyplants.Size = new Size(86, 31);
            btnMyplants.TabIndex = 1;
            btnMyplants.Text = "button2";
            btnMyplants.UseVisualStyleBackColor = true;
            btnMyplants.Click += btnMyplants_Click;
            // 
            // btnHarvestlog
            // 
            btnHarvestlog.Location = new Point(3, 82);
            btnHarvestlog.Margin = new Padding(3, 4, 3, 4);
            btnHarvestlog.Name = "btnHarvestlog";
            btnHarvestlog.Size = new Size(86, 31);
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
            dashBoardPanel.Location = new Point(170, 0);
            dashBoardPanel.Margin = new Padding(3, 4, 3, 4);
            dashBoardPanel.Name = "dashBoardPanel";
            dashBoardPanel.Size = new Size(744, 600);
            dashBoardPanel.TabIndex = 1;
            // 
            // panelReminder
            // 
            panelReminder.BackColor = Color.White;
            panelReminder.Controls.Add(plantNotification);
            panelReminder.Controls.Add(panel2);
            panelReminder.Controls.Add(flpHarvestreminder);
            panelReminder.Controls.Add(label2);
            panelReminder.Location = new Point(8, 69);
            panelReminder.Margin = new Padding(3, 4, 3, 4);
            panelReminder.Name = "panelReminder";
            panelReminder.Size = new Size(438, 260);
            panelReminder.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(202, 219, 183);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(flpCondition);
            panel2.Location = new Point(17, 60);
            panel2.Name = "panel2";
            panel2.Size = new Size(223, 185);
            panel2.TabIndex = 3;
            // 
            // flpCondition
            // 
            flpCondition.BackColor = Color.FromArgb(202, 219, 183);
            flpCondition.Location = new Point(3, 34);
            flpCondition.Margin = new Padding(3, 4, 3, 4);
            flpCondition.Name = "flpCondition";
            flpCondition.Size = new Size(217, 147);
            flpCondition.TabIndex = 0;
            // 
            // flpHarvestreminder
            // 
            flpHarvestreminder.BackColor = Color.FromArgb(202, 219, 183);
            flpHarvestreminder.Controls.Add(label5);
            flpHarvestreminder.Location = new Point(256, 60);
            flpHarvestreminder.Name = "flpHarvestreminder";
            flpHarvestreminder.Size = new Size(165, 185);
            flpHarvestreminder.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 0);
            label5.Name = "label5";
            label5.Size = new Size(122, 20);
            label5.TabIndex = 0;
            label5.Text = "Ready to Harvest";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(358, 11);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Reminder";
            // 
            // pnlMyplants
            // 
            pnlMyplants.Controls.Add(flpMyplants);
            pnlMyplants.Location = new Point(8, 337);
            pnlMyplants.Margin = new Padding(3, 4, 3, 4);
            pnlMyplants.Name = "pnlMyplants";
            pnlMyplants.Size = new Size(438, 259);
            pnlMyplants.TabIndex = 6;
            // 
            // flpMyplants
            // 
            flpMyplants.AutoScroll = true;
            flpMyplants.Controls.Add(checkedListBox1);
            flpMyplants.FlowDirection = FlowDirection.TopDown;
            flpMyplants.Location = new Point(14, 53);
            flpMyplants.Margin = new Padding(3, 4, 3, 4);
            flpMyplants.Name = "flpMyplants";
            flpMyplants.Size = new Size(407, 187);
            flpMyplants.TabIndex = 0;
            flpMyplants.WrapContents = false;
            flpMyplants.Paint += flpMyplants_Paint;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(3, 3);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(9, 4);
            checkedListBox1.TabIndex = 0;
            // 
            // btnNewPlant
            // 
            btnNewPlant.Location = new Point(459, 491);
            btnNewPlant.Margin = new Padding(3, 4, 3, 4);
            btnNewPlant.Name = "btnNewPlant";
            btnNewPlant.Size = new Size(282, 76);
            btnNewPlant.TabIndex = 5;
            btnNewPlant.Text = "+ New Plant";
            btnNewPlant.UseVisualStyleBackColor = true;
            btnNewPlant.Click += btnNewPlant_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(459, 311);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(282, 160);
            panel1.TabIndex = 4;
            // 
            // monthCalendar1
            // 
            monthCalendar1.BackColor = Color.DarkGreen;
            monthCalendar1.ForeColor = Color.DarkGreen;
            monthCalendar1.Location = new Point(459, 79);
            monthCalendar1.Margin = new Padding(10, 12, 10, 12);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(8, 12);
            label1.Name = "label1";
            label1.Size = new Size(142, 60);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 8);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 1;
            label3.Text = "Plant Condition";
            // 
            // plantNotification
            // 
            plantNotification.BackgroundImage = Properties.Resources.notifications;
            plantNotification.BackgroundImageLayout = ImageLayout.Zoom;
            plantNotification.Location = new Point(17, 13);
            plantNotification.Name = "plantNotification";
            plantNotification.Size = new Size(33, 33);
            plantNotification.TabIndex = 4;
            plantNotification.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(dashBoardPanel);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form2";
            Text = "Form2";
            flowLayoutPanel1.ResumeLayout(false);
            dashBoardPanel.ResumeLayout(false);
            dashBoardPanel.PerformLayout();
            panelReminder.ResumeLayout(false);
            panelReminder.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            flpHarvestreminder.ResumeLayout(false);
            flpHarvestreminder.PerformLayout();
            pnlMyplants.ResumeLayout(false);
            flpMyplants.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)plantNotification).EndInit();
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
        private FlowLayoutPanel flpCondition;
        private FlowLayoutPanel flpHarvestreminder;
        private Label label5;
        private Panel panel2;
        private Label label3;
        private PictureBox plantNotification;
    }
}