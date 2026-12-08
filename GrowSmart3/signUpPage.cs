using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace GrowSmart3
{
    public partial class signUpPage : UserControl
    {
        public event Action? BackToLogin;
        private ScaleHelper _scaler = null!;
        public event Action? SignedUp;     // Form1 listens and opens Form2
        private bool _busy;
        public signUpPage()
        {
            InitializeComponent();
            creatingPassword.UseSystemPasswordChar = true;
            passwordConfirm.UseSystemPasswordChar = true;
            PasswordToggle.Attach(creatingPassword, unhidePassword);
            PasswordToggle.Attach(passwordConfirm, unhideConfirmpassword);
            username.PlaceholderText = "Username";
            userEmail.PlaceholderText = "Email";
            creatingPassword.PlaceholderText = "Password";
            passwordConfirm.PlaceholderText = "Confirm Password";
            _scaler = new ScaleHelper(this);
            Resize += (s, e) => _scaler.Apply(ClientSize);
            signUpbtn.Cursor = Cursors.Hand;
            signUpbtn.Click += async (s, e) => await RegisterAsync();
            passwordConfirm.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await RegisterAsync();
            };
        }
        private static bool IsValidEmail(string email)
        {
            try { return new MailAddress(email).Address == email; }
            catch { return false; }
        }

        private async Task RegisterAsync()
        {
            if (_busy) return;

            string user = username.Text.Trim();
            string email = userEmail.Text.Trim();
            string pass = creatingPassword.Text;

            if (user.Length < 3) { Warn("Username must be at least 3 characters."); return; }
            if (!IsValidEmail(email)) { Warn("Please enter a valid email address."); return; }
            if (pass.Length < 8) { Warn("Password must be at least 8 characters."); return; }
            if (pass != passwordConfirm.Text) { Warn("The passwords do not match."); return; }

            _busy = true;
            signUpbtn.Enabled = false;
            try
            {
                var (account, error) = await AuthRepository.RegisterAsync(user, email, pass);
                if (account == null) { Warn(error ?? "Could not create the account."); return; }

                Session.Current = account;      // registered, so log them straight in
                SignedUp?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not create the account");
            }
            finally
            {
                _busy = false;
                signUpbtn.Enabled = true;
            }
        }

        private void Warn(string message) =>
            MessageBox.Show(this, message, "Sign up", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private void signUpPage_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void backTologin_Click(object sender, EventArgs e)
        {
            backTologin.Cursor = Cursors.Hand;
            backTologin.Click += (s, e) => BackToLogin?.Invoke();
        }
    }
}
