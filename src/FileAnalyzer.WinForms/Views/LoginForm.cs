using FileAnalyzer.Core.Authentication;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using Microsoft.Extensions.Logging;

namespace FileAnalyzer.WinForms.Views
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        private readonly ILogger<LoginForm> _logger;

        public LoginForm(AuthService authService, ILogger<LoginForm> logger)
        {
            InitializeComponent();
            _authService = authService;
            _logger = logger;
        }

        public string? SignedInUsername { get; private set; }

        private void LoginForm_Load(object? sender, EventArgs e) => ShowLoginPanel();

        private void lnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => ShowRegisterPanel();

        private void lnkBackToLogin_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => ShowLoginPanel();

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            try
            {
                AuthResult result = _authService.Login(username, txtPassword.Text);

                if (!result.Success)
                {
                    _logger.LogWarning("Sign-in failed for {Username}: {Reason}", username, result.Message);
                    ShowWarning(result.Message, "Login Error");
                    return;
                }

                _logger.LogInformation("User signed in: {Username}", result.Username);
                SignedInUsername = result.Username;
                DialogResult = DialogResult.OK;
            }
            catch (UserStoreException ex)
            {
                _logger.LogError(ex, "User records could not be read during sign-in.");
                ShowError("User records could not be accessed. Please try again later.", "Login Error");
            }
            finally
            {
                txtPassword.Clear();
            }
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            if (txtRegisterPassword.Text != txtConfirmPassword.Text)
            {
                ShowWarning("Passwords do not match.", "Registration Error");
                return;
            }

            try
            {
                AuthResult result = _authService.Register(txtRegisterUsername.Text, txtRegisterPassword.Text);

                if (!result.Success)
                {
                    ShowWarning(result.Message, "Registration Error");
                    return;
                }

                _logger.LogInformation("User registered: {Username}", result.Username);
                MessageBox.Show(result.Message, "Registration Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtUsername.Text = result.Username;
                ClearRegisterFields();
                ShowLoginPanel();
            }
            catch (UserStoreException ex)
            {
                _logger.LogError(ex, "User could not be registered.");
                ShowError("The account could not be saved. Please try again later.", "Registration Error");
            }
        }

        private void ShowLoginPanel()
        {
            pnlRegister.Visible = false;
            pnlLogin.Visible = true;
            pnlLogin.BringToFront();
            AcceptButton = btnLogin;
            ActiveControl = string.IsNullOrEmpty(txtUsername.Text) ? txtUsername : txtPassword;
        }

        private void ShowRegisterPanel()
        {
            pnlLogin.Visible = false;
            pnlRegister.Visible = true;
            pnlRegister.BringToFront();
            AcceptButton = btnRegister;
            ActiveControl = txtRegisterUsername;
        }

        private void ClearRegisterFields()
        {
            txtRegisterUsername.Clear();
            txtRegisterPassword.Clear();
            txtConfirmPassword.Clear();
        }

        private static void ShowWarning(string message, string caption) =>
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void ShowError(string message, string caption) =>
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}