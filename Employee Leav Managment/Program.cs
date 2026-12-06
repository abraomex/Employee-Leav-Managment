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
