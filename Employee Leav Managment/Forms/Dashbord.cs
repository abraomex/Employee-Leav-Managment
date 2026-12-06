using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Dashbord : Form
    {
        private readonly ApiClient apiClient;

        public Dashbord(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();
            Load += Dashboard_Load;
        }

        private async void Dashboard_Load(object? sender, EventArgs e)
        {
            try
            {
                var employees = await apiClient.GetAllEmployeesAsync();
                var departments = await apiClient.GetAllDepartmentsAsync();
                var requests = await apiClient.GetAllLeaveRequestsAsync();

                totalemployee.Text = $"{employees.Count}\nTotal Employees";
                totalDepartment.Text = $"{departments.Count}\nDepartments";
                onLeaveEmp.Text = $"{requests.Where(IsOnLeave).Select(request => request.EmployeeId).Distinct().Count()}\nEmployees On Leave";
                totalRequest.Text = $"{requests.Count}\nTotal Requests";
                pendingRequest.Text = $"{requests.Count(request => IsPending(request.Status))}\nPending Requests";
                approvedRequests.Text = $"{requests.Count(request => IsApproved(request.Status))}\nApproved Requests";
                rejectedRequest.Text = $"{requests.Count(request => IsRejected(request.Status))}\nRejected Requests";
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load dashboard data. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool IsOnLeave(LeaveRequestDto request)
        {
            return IsApproved(request.Status)
                && request.StartDate.Date <= DateTime.Today
                && request.EndDate.Date >= DateTime.Today;
        }

        private static bool IsPending(string status)
        {
            return string.Equals(status, "Submitted", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsApproved(string status)
        {
            return string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "Pending Clearance", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsRejected(string status)
        {
            return string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase);
        }
    }
}
