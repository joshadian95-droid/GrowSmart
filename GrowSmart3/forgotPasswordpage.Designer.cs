namespace GrowSmart3
{
    partial class forgotPasswordpage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(forgotPasswordpage));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            userEmail = new TextBox();
            panel3 = new Panel();
            unhidePassword = new PictureBox();
            pictureBox2 = new PictureBox();
            unhideConfirmpassword = new PictureBox();
            pictureBox4 = new PictureBox();
            passwordRow = new TextBox();
            label1 = new Label();
            saveNewpassword = new Label();
            backLabel = new Label();
            sendCodeButton = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)unhidePassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unhideConfirmpassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImageLayout = ImageLayout.None;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(userEmail);
            panel1.Location = new Point(14, 99);
            panel1.Name = "panel1";
            panel1.Size = new Size(333, 42);
            panel1.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(47, 36);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // userEmail
            // 
            userEmail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            userEmail.BackColor = Color.FromArgb(247, 255, 243);
            userEmail.BorderStyle = BorderStyle.None;
            userEmail.Location = new Point(54, 10);
            userEmail.Name = "userEmail";
            userEmail.Size = new Size(274, 20);
            userEmail.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackgroundImageLayout = ImageLayout.None;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(unhidePassword);
            panel3.Controls.Add(pictureBox2);
            panel3.Controls.Add(unhideConfirmpassword);
            panel3.Controls.Add(pictureBox4);
            panel3.Controls.Add(passwordRow);
            panel3.Location = new Point(14, 195);
            panel3.Name = "panel3";
            panel3.Size = new Size(333, 42);
            panel3.TabIndex = 6;
            // 
            // unhidePassword
            // 
            unhidePassword.BackgroundImage = (Image)resources.GetObject("unhidePassword.BackgroundImage");
            unhidePassword.BackgroundImageLayout = ImageLayout.Zoom;
            unhidePassword.Location = new Point(281, 1);
            unhidePassword.Name = "unhidePassword";
            unhidePassword.Size = new Size(47, 36);
            unhidePassword.TabIndex = 7;
            unhidePassword.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Location = new Point(278, 1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 0);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // unhideConfirmpassword
            // 
            unhideConfirmpassword.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            unhideConfirmpassword.BackgroundImage = (Image)resources.GetObject("unhideConfirmpassword.BackgroundImage");
            unhideConfirmpassword.BackgroundImageLayout = ImageLayout.Zoom;
            unhideConfirmpassword.Location = new Point(413, -1);
            unhideConfirmpassword.Name = "unhideConfirmpassword";
            unhideConfirmpassword.Size = new Size(50, 0);
            unhideConfirmpassword.TabIndex = 5;
            unhideConfirmpassword.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox4.Location = new Point(3, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(47, 36);
            pictureBox4.TabIndex = 2;
            pictureBox4.TabStop = false;
            // 
            // passwordRow
            // 
            passwordRow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            passwordRow.BackColor = Color.FromArgb(247, 255, 243);
            passwordRow.BorderStyle = BorderStyle.None;
            passwordRow.Location = new Point(56, 10);
            passwordRow.Name = "passwordRow";
            passwordRow.Size = new Size(216, 20);
            passwordRow.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 16.2F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(45, 69, 47);
            label1.Location = new Point(58, 31);
            label1.Name = "label1";
            label1.Size = new Size(250, 34);
            label1.TabIndex = 7;
            label1.Text = "Forgot Password";
            // 
            // saveNewpassword
            // 
            saveNewpassword.AutoSize = true;
            saveNewpassword.BorderStyle = BorderStyle.FixedSingle;
            saveNewpassword.Font = new Font("Segoe UI", 12F);
            saveNewpassword.Location = new Point(152, 266);
            saveNewpassword.Name = "saveNewpassword";
            saveNewpassword.Size = new Size(55, 30);
            saveNewpassword.TabIndex = 8;
            saveNewpassword.Text = "Save";
            saveNewpassword.Click += saveNewpassword_Click;
            // 
            // backLabel
            // 
            backLabel.AutoSize = true;
            backLabel.Font = new Font("Segoe UI", 16F);
            backLabel.Location = new Point(14, 28);
            backLabel.Name = "backLabel";
            backLabel.Size = new Size(35, 37);
            backLabel.TabIndex = 9;
            backLabel.Text = "<";
            // 
            // sendCodeButton
            // 
            sendCodeButton.AutoSize = true;
            sendCodeButton.Location = new Point(266, 160);
            sendCodeButton.Name = "sendCodeButton";
            sendCodeButton.Size = new Size(81, 20);
            sendCodeButton.TabIndex = 10;
            sendCodeButton.Text = "Send Code";
            sendCodeButton.Click += sendCodeButton_Click;
            // 
            // forgotPasswordpage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 255, 243);
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(sendCodeButton);
            Controls.Add(backLabel);
            Controls.Add(saveNewpassword);
            Controls.Add(label1);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "forgotPasswordpage";
            Size = new Size(359, 352);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)unhidePassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)unhideConfirmpassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private TextBox userEmail;
        private Panel panel3;
        private PictureBox unhideConfirmpassword;
        private PictureBox pictureBox4;
        private TextBox passwordRow;
        private PictureBox pictureBox2;
        private Label label1;
        private Label saveNewpassword;
        private Label backLabel;
        private PictureBox unhidePassword;
        private Label sendCodeButton;
    }
}
