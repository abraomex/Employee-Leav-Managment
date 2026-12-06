using System;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Login : Form
    {
        private readonly ApiClient apiClient;

        public Login(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();
        }

        private async void loginButton_Click(object? sender, EventArgs e)
        {
            loginButton.Enabled = false;
            errorLabel.Text = string.Empty;

            try
            {
                LoginResponseDto? result = await apiClient.LoginAsync(new LoginDto
                {
                    UserName = usernameTextBox.Text.Trim(),
                    Password = passwordTextBox.Text
                });

                if (result == null)
                {
                    errorLabel.Text = "Invalid username or password.";
                    passwordTextBox.Clear();
                    passwordTextBox.Focus();
                    return;
                }

                apiClient.CurrentLogin = result;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                errorLabel.Text = "Unable to reach the server.";
            }
            finally
            {
                loginButton.Enabled = true;
            }
        }
    }
}
