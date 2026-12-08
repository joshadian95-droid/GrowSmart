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
            btnDashboard = new Button();
            btnMyplants = new Button();
            btnHarvestlog = new Button();
            dashBoardPanel = new Panel();
            panel4 = new Panel();
            btnNextmonth = new Button();
            btnPreviousmonth = new Button();
            calendarCell = new FlowLayoutPanel();
            lblSat = new Label();
            lblFri = new Label();
            lblThu = new Label();
            lblWed = new Label();
            lblTue = new Label();
            lblMon = new Label();
            lblSun = new Label();
            lblDate = new Label();
            panelReminder = new Panel();
            panel3 = new Panel();
            label4 = new Label();
            flpHarvestreminder = new FlowLayoutPanel();
            plantNotification = new PictureBox();
            panel2 = new Panel();
            label3 = new Label();
            flpCondition = new FlowLayoutPanel();
            label2 = new Label();
            pnlMyplants = new Panel();
            label5 = new Label();
            flpMyplants = new FlowLayoutPanel();
            checkedListBox1 = new CheckedListBox();
            btnNewPlant = new Button();
            panel1 = new Panel();
            userName = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel5 = new Panel();
            logOutbutton = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            flpExpenselist = new FlowLayoutPanel();
            totalExpense = new Label();
            addFertilizer = new Label();
            dashBoardPanel.SuspendLayout();
            panel4.SuspendLayout();
            panelReminder.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)plantNotification).BeginInit();
            panel2.SuspendLayout();
            pnlMyplants.SuspendLayout();
            flpMyplants.SuspendLayout();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Location = new Point(35, 153);
            btnDashboard.Margin = new Padding(3, 4, 3, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(98, 31);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnMyplants
            // 
            btnMyplants.Location = new Point(35, 201);
            btnMyplants.Margin = new Padding(3, 4, 3, 4);
            btnMyplants.Name = "btnMyplants";
            btnMyplants.Size = new Size(98, 31);
            btnMyplants.TabIndex = 1;
            btnMyplants.Text = "My Plants";
            btnMyplants.UseVisualStyleBackColor = true;
            btnMyplants.Click += btnMyplants_Click;
            // 
            // btnHarvestlog
            // 
            btnHarvestlog.Location = new Point(35, 255);
            btnHarvestlog.Margin = new Padding(3, 4, 3, 4);
            btnHarvestlog.Name = "btnHarvestlog";
            btnHarvestlog.Size = new Size(98, 31);
            btnHarvestlog.TabIndex = 2;
            btnHarvestlog.Text = "Harvest Log";
            btnHarvestlog.UseVisualStyleBackColor = true;
            btnHarvestlog.Click += btnHarvestlog_Click;
            // 
            // dashBoardPanel
            // 
            dashBoardPanel.BackColor = Color.FromArgb(15, 61, 36);
            dashBoardPanel.BackgroundImage = (Image)resources.GetObject("dashBoardPanel.BackgroundImage");
            dashBoardPanel.BackgroundImageLayout = ImageLayout.Stretch;
            dashBoardPanel.Controls.Add(panel4);
            dashBoardPanel.Controls.Add(panelReminder);
            dashBoardPanel.Controls.Add(pnlMyplants);
            dashBoardPanel.Controls.Add(btnNewPlant);
            dashBoardPanel.Controls.Add(panel1);
            dashBoardPanel.Controls.Add(userName);
            dashBoardPanel.Dock = DockStyle.Fill;
            dashBoardPanel.Location = new Point(170, 0);
            dashBoardPanel.Margin = new Padding(3, 4, 3, 4);
            dashBoardPanel.Name = "dashBoardPanel";
            dashBoardPanel.Size = new Size(744, 600);
            dashBoardPanel.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnNextmonth);
            panel4.Controls.Add(btnPreviousmonth);
            panel4.Controls.Add(calendarCell);
            panel4.Controls.Add(lblSat);
            panel4.Controls.Add(lblFri);
            panel4.Controls.Add(lblThu);
            panel4.Controls.Add(lblWed);
            panel4.Controls.Add(lblTue);
            panel4.Controls.Add(lblMon);
            panel4.Controls.Add(lblSun);
            panel4.Controls.Add(lblDate);
            panel4.Location = new Point(452, 69);
            panel4.Name = "panel4";
            panel4.Size = new Size(289, 278);
            panel4.TabIndex = 8;
            // 
            // btnNextmonth
            // 
            btnNextmonth.BackColor = Color.Transparent;
            btnNextmonth.ImageAlign = ContentAlignment.TopCenter;
            btnNextmonth.Location = new Point(249, 9);
            btnNextmonth.Name = "btnNextmonth";
            btnNextmonth.Size = new Size(20, 31);
            btnNextmonth.TabIndex = 10;
            btnNextmonth.Text = ">";
            btnNextmonth.TextAlign = ContentAlignment.TopCenter;
            btnNextmonth.UseVisualStyleBackColor = false;
            // 
            // btnPreviousmonth
            // 
            btnPreviousmonth.BackColor = Color.Transparent;
            btnPreviousmonth.Location = new Point(225, 9);
            btnPreviousmonth.Name = "btnPreviousmonth";
            btnPreviousmonth.Size = new Size(20, 31);
            btnPreviousmonth.TabIndex = 9;
            btnPreviousmonth.Text = "<";
            btnPreviousmonth.UseVisualStyleBackColor = false;
            // 
            // calendarCell
            // 
            calendarCell.Location = new Point(0, 68);
            calendarCell.Name = "calendarCell";
            calendarCell.Size = new Size(289, 210);
            calendarCell.TabIndex = 8;
            // 
            // lblSat
            // 
            lblSat.AutoSize = true;
            lblSat.BackColor = Color.Transparent;
            lblSat.Font = new Font("Segoe UI", 6F);
            lblSat.ForeColor = SystemColors.ControlLightLight;
            lblSat.Location = new Point(262, 48);
            lblSat.Name = "lblSat";
            lblSat.Size = new Size(18, 12);
            lblSat.TabIndex = 7;
            lblSat.Text = "Sat";
            // 
            // lblFri
            // 
            lblFri.AutoSize = true;
            lblFri.BackColor = Color.Transparent;
            lblFri.Font = new Font("Segoe UI", 6F);
            lblFri.ForeColor = SystemColors.ControlLightLight;
            lblFri.Location = new Point(225, 48);
            lblFri.Name = "lblFri";
            lblFri.Size = new Size(15, 12);
            lblFri.TabIndex = 6;
            lblFri.Text = "Fri";
            // 
            // lblThu
            // 
            lblThu.AutoSize = true;
            lblThu.BackColor = Color.Transparent;
            lblThu.Font = new Font("Segoe UI", 6F);
            lblThu.ForeColor = SystemColors.ControlLightLight;
            lblThu.Location = new Point(180, 48);
            lblThu.Name = "lblThu";
            lblThu.Size = new Size(22, 12);
            lblThu.TabIndex = 5;
            lblThu.Text = "Thu";
            // 
            // lblWed
            // 
            lblWed.AutoSize = true;
            lblWed.BackColor = Color.Transparent;
            lblWed.Font = new Font("Segoe UI", 6F);
            lblWed.ForeColor = SystemColors.ControlLightLight;
            lblWed.Location = new Point(139, 48);
            lblWed.Name = "lblWed";
            lblWed.Size = new Size(25, 12);
            lblWed.TabIndex = 4;
            lblWed.Text = "Wed";
            // 
            // lblTue
            // 
            lblTue.AutoSize = true;
            lblTue.BackColor = Color.Transparent;
            lblTue.Font = new Font("Segoe UI", 6F);
            lblTue.ForeColor = SystemColors.ControlLightLight;
            lblTue.Location = new Point(96, 48);
            lblTue.Name = "lblTue";
            lblTue.Size = new Size(21, 12);
            lblTue.TabIndex = 3;
            lblTue.Text = "Tue";
            // 
            // lblMon
            // 
            lblMon.AutoSize = true;
            lblMon.BackColor = Color.Transparent;
            lblMon.Font = new Font("Segoe UI", 6F);
            lblMon.ForeColor = SystemColors.ControlLightLight;
            lblMon.Location = new Point(51, 48);
            lblMon.Name = "lblMon";
            lblMon.Size = new Size(26, 12);
            lblMon.TabIndex = 2;
            lblMon.Text = "Mon";
            // 
            // lblSun
            // 
            lblSun.AutoSize = true;
            lblSun.BackColor = Color.Transparent;
            lblSun.Font = new Font("Segoe UI", 6F);
            lblSun.ForeColor = SystemColors.ControlLightLight;
            lblSun.Location = new Point(7, 48);
            lblSun.Name = "lblSun";
            lblSun.Size = new Size(22, 12);
            lblSun.TabIndex = 1;
            lblSun.Text = "Sun";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.Transparent;
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(7, 13);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(50, 20);
            lblDate.TabIndex = 0;
            lblDate.Text = "label5";
            // 
            // panelReminder
            // 
            panelReminder.BackColor = Color.White;
            panelReminder.Controls.Add(panel3);
            panelReminder.Controls.Add(plantNotification);
            panelReminder.Controls.Add(panel2);
            panelReminder.Controls.Add(label2);
            panelReminder.Location = new Point(8, 69);
            panelReminder.Margin = new Padding(3, 4, 3, 4);
            panelReminder.Name = "panelReminder";
            panelReminder.Size = new Size(438, 260);
            panelReminder.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(202, 219, 183);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(flpHarvestreminder);
            panel3.Location = new Point(246, 60);
            panel3.Name = "panel3";
            panel3.Size = new Size(185, 185);
            panel3.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 7);
            label4.Name = "label4";
            label4.Size = new Size(124, 20);
            label4.TabIndex = 3;
            label4.Text = "Ready To Harvest";
            // 
            // flpHarvestreminder
            // 
            flpHarvestreminder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            flpHarvestreminder.AutoSize = true;
            flpHarvestreminder.BackColor = Color.FromArgb(202, 219, 183);
            flpHarvestreminder.Location = new Point(3, 30);
            flpHarvestreminder.Name = "flpHarvestreminder";
            flpHarvestreminder.Size = new Size(179, 151);
            flpHarvestreminder.TabIndex = 2;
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 8);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 1;
            label3.Text = "Plant Condition";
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(329, 21);
            label2.Name = "label2";
            label2.Size = new Size(92, 25);
            label2.TabIndex = 1;
            label2.Text = "Reminder";
            // 
            // pnlMyplants
            // 
            pnlMyplants.Controls.Add(label5);
            pnlMyplants.Controls.Add(flpMyplants);
            pnlMyplants.Location = new Point(8, 337);
            pnlMyplants.Margin = new Padding(3, 4, 3, 4);
            pnlMyplants.Name = "pnlMyplants";
            pnlMyplants.Size = new Size(438, 259);
            pnlMyplants.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.WhiteSmoke;
            label5.Location = new Point(17, 17);
            label5.Name = "label5";
            label5.Size = new Size(97, 28);
            label5.TabIndex = 1;
            label5.Text = "My Plants";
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
            btnNewPlant.Location = new Point(459, 511);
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
            panel1.Controls.Add(addFertilizer);
            panel1.Controls.Add(totalExpense);
            panel1.Controls.Add(flpExpenselist);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(459, 354);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(282, 149);
            panel1.TabIndex = 4;
            // 
            // userName
            // 
            userName.AutoSize = true;
            userName.BackColor = Color.Transparent;
            userName.Font = new Font("Segoe UI Semibold", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userName.ForeColor = Color.FromArgb(244, 255, 233);
            userName.Location = new Point(6, 5);
            userName.Name = "userName";
            userName.Size = new Size(130, 60);
            userName.TabIndex = 0;
            userName.Text = "Hello";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(247, 255, 243);
            flowLayoutPanel1.Controls.Add(panel5);
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(170, 600);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.WrapContents = false;
            // 
            // panel5
            // 
            panel5.Controls.Add(logOutbutton);
            panel5.Controls.Add(pictureBox1);
            panel5.Controls.Add(btnHarvestlog);
            panel5.Controls.Add(btnDashboard);
            panel5.Controls.Add(btnMyplants);
            panel5.Location = new Point(3, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(170, 597);
            panel5.TabIndex = 0;
            // 
            // logOutbutton
            // 
            logOutbutton.AutoSize = true;
            logOutbutton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            logOutbutton.Location = new Point(42, 519);
            logOutbutton.Name = "logOutbutton";
            logOutbutton.Size = new Size(83, 28);
            logOutbutton.TabIndex = 4;
            logOutbutton.Text = "Log out";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.dahon_1;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(21, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 103);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(3, 8);
            label1.Name = "label1";
            label1.Size = new Size(124, 20);
            label1.TabIndex = 0;
            label1.Text = "Fertilizer Expense";
            // 
            // flpExpenselist
            // 
            flpExpenselist.Location = new Point(12, 36);
            flpExpenselist.Name = "flpExpenselist";
            flpExpenselist.Size = new Size(250, 82);
            flpExpenselist.TabIndex = 1;
            // 
            // totalExpense
            // 
            totalExpense.AutoSize = true;
            totalExpense.ForeColor = SystemColors.ButtonHighlight;
            totalExpense.Location = new Point(173, 121);
            totalExpense.Name = "totalExpense";
            totalExpense.Size = new Size(45, 20);
            totalExpense.TabIndex = 2;
            totalExpense.Text = "Total:";
            // 
            // addFertilizer
            // 
            addFertilizer.AutoSize = true;
            addFertilizer.Font = new Font("Segoe UI", 12F);
            addFertilizer.ForeColor = SystemColors.ButtonHighlight;
            addFertilizer.Location = new Point(236, 1);
            addFertilizer.Name = "addFertilizer";
            addFertilizer.Size = new Size(26, 28);
            addFertilizer.TabIndex = 3;
            addFertilizer.Text = "+";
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
            dashBoardPanel.ResumeLayout(false);
            dashBoardPanel.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panelReminder.ResumeLayout(false);
            panelReminder.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)plantNotification).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlMyplants.ResumeLayout(false);
            pnlMyplants.PerformLayout();
            flpMyplants.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel dashBoardPanel;
        private Label userName;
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
        private Panel panel2;
        private Label label3;
        private PictureBox plantNotification;
        private Panel panel3;
        private Label label4;
        private Panel panel4;
        private Label lblDate;
        private Label lblSat;
        private Label lblFri;
        private Label lblThu;
        private Label lblWed;
        private Label lblTue;
        private Label lblMon;
        private Label lblSun;
        private FlowLayoutPanel calendarCell;
        private Button btnNextmonth;
        private Button btnPreviousmonth;
        private Label label5;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel5;
        private PictureBox pictureBox1;
        private Label logOutbutton;
        private Label label1;
        private FlowLayoutPanel flpExpenselist;
        private Label totalExpense;
        private Label addFertilizer;
    }
}