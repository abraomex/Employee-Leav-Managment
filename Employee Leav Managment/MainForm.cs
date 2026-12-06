
using EmployeeLeaveManagment.Desktop.Forms;
using System;
using System.Configuration;
using System.Windows.Forms;

namespace EmployeeLeaveManagment.Desktop
{
    public partial class MainForm : Form
    {
        private Form? activeForm = null;

        public ApiClient ApiClient { get; }

        public MainForm(ApiClient apiClient)
        {
            ApiClient = apiClient;
            InitializeComponent();
        }

        // Load child forms inside the display container
        private void OpenView(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
            }

            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            display.Controls.Clear();
            display.Controls.Add(childForm);

            childForm.Show();
        }

        // Load Dashboard when application starts
        private void Form1_Load(object sender, EventArgs e)
        {
            OpenView(new Dashbord(ApiClient));
        }

       

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void display_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void Employee_Click_1(object sender, EventArgs e)
        {
            OpenView(new Employee(ApiClient));
        }

        private void Departments_Click_1(object sender, EventArgs e)
        {
            OpenView(new Departments(ApiClient));
        }

        private void UserRoles_Click_1(object sender, EventArgs e)
        {
            OpenView(new User_Roles(ApiClient));
        }

        private void LeaveRequests_Click_1(object sender, EventArgs e)
        {
            OpenView(new Leave_Request(ApiClient));
        }

        private void Approval_Click_1(object sender, EventArgs e)
        {
            OpenView(new Approvals(ApiClient));
        }

        private void ClearanceDesk_Click_1(object sender, EventArgs e)
        {
            OpenView(new Clearance_desk(ApiClient));
        }

        private void Configuration_Click_1(object sender, EventArgs e)
        {
            OpenView(new Configration(ApiClient));
        }

        private void Report_Click_1(object sender, EventArgs e)
        {
            OpenView(new Reports(ApiClient));
        }

        private void dashbord_Click(object sender, EventArgs e)
        {
            OpenView(new Dashbord(ApiClient));
        }
    }
}
