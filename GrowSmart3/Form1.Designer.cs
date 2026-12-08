namespace GrowSmart3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            signUpbutton = new Label();
            panel6 = new Panel();
            loginButton = new Label();
            rememberUser = new CheckBox();
            forgotPassword = new Label();
            panel5 = new Panel();
            unhidePassword = new PictureBox();
            pictureBox3 = new PictureBox();
            password = new TextBox();
            panel4 = new Panel();
            pictureBox2 = new PictureBox();
            username = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)unhidePassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(914, 600);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(202, 219, 183);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(97, 17);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(710, 568);
            panel2.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(247, 255, 243);
            panel3.Controls.Add(signUpbutton);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(rememberUser);
            panel3.Controls.Add(forgotPassword);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(338, 46);
            panel3.Name = "panel3";
            panel3.Size = new Size(361, 447);
            panel3.TabIndex = 2;
            // 
            // signUpbutton
            // 
            signUpbutton.AutoSize = true;
            signUpbutton.Location = new Point(152, 370);
            signUpbutton.Name = "signUpbutton";
            signUpbutton.Size = new Size(61, 20);
            signUpbutton.TabIndex = 8;
            signUpbutton.Text = "Sign Up";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(45, 69, 47);
            panel6.Controls.Add(loginButton);
            panel6.Location = new Point(122, 331);
            panel6.Name = "panel6";
            panel6.Size = new Size(118, 30);
            panel6.TabIndex = 7;
            // 
            // loginButton
            // 
            loginButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            loginButton.AutoSize = true;
            loginButton.ForeColor = SystemColors.ButtonHighlight;
            loginButton.Location = new Point(35, 5);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(50, 20);
            loginButton.TabIndex = 0;
            loginButton.Text = "Log In";
            // 
            // rememberUser
            // 
            rememberUser.AutoSize = true;
            rememberUser.Location = new Point(13, 247);
            rememberUser.Name = "rememberUser";
            rememberUser.Size = new Size(129, 24);
            rememberUser.TabIndex = 6;
            rememberUser.Text = "Remember Me";
            rememberUser.UseVisualStyleBackColor = true;
            // 
            // forgotPassword
            // 
            forgotPassword.AutoSize = true;
            forgotPassword.Location = new Point(228, 219);
            forgotPassword.Name = "forgotPassword";
            forgotPassword.Size = new Size(118, 20);
            forgotPassword.TabIndex = 4;
            forgotPassword.Text = "Forgot Password";
            // 
            // panel5
            // 
            panel5.BackgroundImageLayout = ImageLayout.None;
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(unhidePassword);
            panel5.Controls.Add(pictureBox3);
            panel5.Controls.Add(password);
            panel5.Location = new Point(13, 164);
            panel5.Name = "panel5";
            panel5.Size = new Size(333, 42);
            panel5.TabIndex = 3;
            // 
            // unhidePassword
            // 
            unhidePassword.BackgroundImage = (Image)resources.GetObject("unhidePassword.BackgroundImage");
            unhidePassword.BackgroundImageLayout = ImageLayout.Zoom;
            unhidePassword.Location = new Point(281, 5);
            unhidePassword.Name = "unhidePassword";
            unhidePassword.Size = new Size(47, 36);
            unhidePassword.TabIndex = 3;
            unhidePassword.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox3.Location = new Point(3, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(47, 36);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // password
            // 
            password.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            password.BackColor = Color.FromArgb(247, 255, 243);
            password.BorderStyle = BorderStyle.None;
            password.Location = new Point(54, 10);
            password.Name = "password";
            password.Size = new Size(221, 20);
            password.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.BackgroundImageLayout = ImageLayout.None;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(pictureBox2);
            panel4.Controls.Add(username);
            panel4.Location = new Point(13, 101);
            panel4.Name = "panel4";
            panel4.Size = new Size(333, 42);
            panel4.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.user;
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Location = new Point(3, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(47, 36);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // username
            // 
            username.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            username.BackColor = Color.FromArgb(247, 255, 243);
            username.BorderStyle = BorderStyle.None;
            username.Location = new Point(54, 10);
            username.Name = "username";
            username.Size = new Size(274, 20);
            username.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(45, 69, 47);
            label1.ImageAlign = ContentAlignment.TopCenter;
            label1.Location = new Point(69, 28);
            label1.Name = "label1";
            label1.Size = new Size(231, 34);
            label1.TabIndex = 0;
            label1.Text = "Welcome Back!";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(3, 88);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(329, 336);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Minimized;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)unhidePassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Panel panel3;
        private TextBox username;
        private Label label1;
        private Panel panel4;
        private PictureBox pictureBox2;
        private Panel panel5;
        private PictureBox pictureBox3;
        private TextBox password;
        private Label forgotPassword;
        private Label signUpbutton;
        private Panel panel6;
        private Label loginButton;
        private CheckBox rememberUser;
        private PictureBox unhidePassword;
    }
}
