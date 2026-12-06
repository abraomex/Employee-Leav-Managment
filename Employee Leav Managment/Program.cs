using System;
using System.Net.Http;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.Forms;

namespace EmployeeLeaveManagment.Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
            {
                if (e.Exception is ObjectDisposedException)
                {
                    return;
                }

                MessageBox.Show($"Unexpected error: {e.Exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            var httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5200/")
            };

            var apiClient = new ApiClient(httpClient);

            using Login login = new(apiClient);

            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm(apiClient));
            }
        }
    }
}
