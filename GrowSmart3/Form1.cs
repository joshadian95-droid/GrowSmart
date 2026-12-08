namespace GrowSmart3
{
    public partial class Form1 : Form
    {
        private bool _busy;
        private signUpPage? _signUpPage;
        private forgotPasswordpage? _forgotPage;
        private readonly ScaleHelper _scaler;
        private readonly Control _card;
        private readonly Size _formDesign;
        private readonly List<Control> _hiddenLogin = new();   // needs: using System.Collections.Generic;
        public Form1()
        {
            InitializeComponent();
            password.UseSystemPasswordChar = true;
            PasswordToggle.Attach(password, unhidePassword);
            username.PlaceholderText = "Username";
            password.PlaceholderText = "Password";
            // autofill from "Remember me"
            if (RememberStore.Load() is { } saved)
            {
                username.Text = saved.User;
                password.Text = saved.Pass;
                rememberUser.Checked = true;
            }

            loginButton.Cursor = Cursors.Hand;
            loginButton.Click += async (s, e) => await LoginAsync();
            password.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await LoginAsync();
            };

            signUpbutton.Cursor = Cursors.Hand;
            signUpbutton.Click += (s, e) => ShowSignUp();
            forgotPassword.Cursor = Cursors.Hand;
            forgotPassword.Click += (s, e) => ShowForgotPassword();
            DoubleBuffered = true;

            _card = panel3.Parent!;                          // the container of the logo and the white login panel
            _card.Dock = DockStyle.None;
            _card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _formDesign = ClientSize;                        // the designed window size
            _scaler = new ScaleHelper(_card);                // captures every control inside the card

            Resize += (s, e) => ScaleForm();
            Load += (s, e) => ScaleForm();
        }
        private async Task LoginAsync()
        {
            if (_busy) return;

            string user = username.Text.Trim();
            if (user.Length == 0 || password.Text.Length == 0)
            {
                MessageBox.Show(this, "Please enter your username and password.", "Log in");
                return;
            }

            _busy = true;
            loginButton.Enabled = false;
            try
            {
                var account = await AuthRepository.LoginAsync(user, password.Text);
                if (account == null)
                {
                    MessageBox.Show(this, "Incorrect username or password.", "Log in",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Session.Current = account;

                if (rememberUser.Checked) RememberStore.Save(user, password.Text);
                else RememberStore.Clear();

                OpenMain();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not log in");
            }
            finally
            {
                _busy = false;
                loginButton.Enabled = true;
            }
        }

        private void OpenMain()
        {
            var main = new Form2();
            main.FormClosed += (s, e) =>
            {
                if (main.LoggedOut) ShowLoginAgain();   // log out: back to the login screen
                else Close();                           // window closed: end the app
            };
            main.Show();
            Hide();
        }
        private void ShowLoginAgain()
        {
            // if "Remember me" was used, keep it filled in; otherwise start with empty boxes
            if (RememberStore.Load() is { } saved)
            {
                username.Text = saved.User;
                password.Text = saved.Pass;
                rememberUser.Checked = true;
            }
            else
            {
                username.Clear();
                password.Clear();
                rememberUser.Checked = false;
            }

            ShowLogin();                  // hides the sign-up page and restores the login controls
            Show();
            Activate();
        }
        private void ShowForgotPassword()
        {
            if (_forgotPage == null)
            {
                _forgotPage = new forgotPasswordpage { Dock = DockStyle.Fill, Visible = false };
                _forgotPage.BackToLogin += ShowLogin;
                panel3.Controls.Add(_forgotPage);
            }
            ShowPage(_forgotPage);
        }

        private void ShowSignUp()
        {
            if (_signUpPage == null)
            {
                _signUpPage = new signUpPage { Dock = DockStyle.Fill, Visible = false };
                _signUpPage.SignedUp += OpenMain;
                _signUpPage.BackToLogin += ShowLogin;
                panel3.Controls.Add(_signUpPage);
            }
            ShowPage(_signUpPage);
        }

        private void ShowPage(Control page)
        {
            _hiddenLogin.Clear();
            foreach (Control c in panel3.Controls)
                if (c != page && c != _signUpPage && c != _forgotPage && c.Visible)
                {
                    _hiddenLogin.Add(c);
                    c.Visible = false;
                }
            page.Visible = true;
            page.BringToFront();
        }

        private void ShowLogin()
        {
            if (_signUpPage != null) _signUpPage.Visible = false;
            if (_forgotPage != null) _forgotPage.Visible = false;
            foreach (var c in _hiddenLogin) c.Visible = true;
            _hiddenLogin.Clear();

            // the saved "Remember me" password may be outdated after a reset
            if (RememberStore.Load() is { } saved)
            {
                username.Text = saved.User;
                password.Text = saved.Pass;
                rememberUser.Checked = true;
            }
            else
            {
                password.Clear();
                rememberUser.Checked = false;
            }
        }
        private void ScaleForm()
        {
            if (_formDesign.IsEmpty || ClientSize.Width == 0 || ClientSize.Height == 0) return;   // minimized

            float f = Math.Min((float)ClientSize.Width / _formDesign.Width,
                               (float)ClientSize.Height / _formDesign.Height);

            SuspendLayout();
            _scaler.ApplyUniform(f);                     // the card and everything inside it
            _card.Location = new Point((ClientSize.Width - _card.Width) / 2,
                                       (ClientSize.Height - _card.Height) / 2);
            ResumeLayout(true);
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            Form2 dashboard = new Form2();
            this.Hide();
            dashboard.Show();
        }
    }
}
