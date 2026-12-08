using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
namespace GrowSmart3
{
    public partial class forgotPasswordpage : UserControl
    {
        public event Action? BackToLogin;
        private string? _code;
        private DateTime _expiry;
        private string _email = "";
        private int _attempts;
        private bool _busy;
        private ScaleHelper _scaler = null!;
        private Control _card = null!;      // the big green panel that holds the logo and panel3
        private Size _formDesign;
        public forgotPasswordpage()
        {
            InitializeComponent();
            userEmail.PlaceholderText = "Email";
            passwordRow.PlaceholderText = "New password";

            passwordRow.UseSystemPasswordChar = true;
            PasswordToggle.Attach(passwordRow, unhidePassword);   // same helper Form1 uses; use your own control names

            saveNewpassword.Cursor = Cursors.Hand;
            backLabel.Cursor = Cursors.Hand;
            _scaler = new ScaleHelper(this);
            Resize += (s, e) => _scaler.Apply(ClientSize);
            SetStep2(false);
            backLabel.Click += (s, e) => { ResetForm(); BackToLogin?.Invoke(); };
        }
        private void SetStep2(bool on)
        {
            passwordRow.Visible = on;
            saveNewpassword.Visible = on;
        }

        private void ResetForm()
        {
            userEmail.Clear(); passwordRow.Clear();
            userEmail.ReadOnly = false;
            _email = "";
            SetStep2(false);
        }

        // "Send Code" label: rename its text to "Continue"
        private async void sendCodeButton_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            string email = userEmail.Text.Trim();
            if (email.Length == 0)
            {
                MessageBox.Show(this, "Please enter your email.", "Forgot password");
                return;
            }

            _busy = true;
            try
            {
                if (!await AuthRepository.EmailExistsAsync(email))
                {
                    MessageBox.Show(this, "No account is registered with that email.", "Forgot password");
                    return;
                }
                _email = email;
                userEmail.ReadOnly = true;
                SetStep2(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Forgot password");
            }
            finally { _busy = false; }
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private async void saveNewpassword_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            if (passwordRow.Text.Length < 6)
            {
                MessageBox.Show(this, "Password must be at least 6 characters.", "Forgot password");
                return;
            }

            _busy = true;
            try
            {
                await AuthRepository.ResetPasswordAsync(_email, passwordRow.Text);
                RememberStore.Clear();
                MessageBox.Show(this, "Password changed! You can now log in.", "Forgot password");
                ResetForm();
                BackToLogin?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not reset password");
            }
            finally { _busy = false; }
        }
    }
}
