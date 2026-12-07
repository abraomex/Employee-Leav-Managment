using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Employee : Form
    {
        private readonly ApiClient apiClient;

        public Employee(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            comDepart.Items.Add("All departments");

            comStatus.Items.AddRange(new object[]
            {
                "All status",
                "Active",
                "Deactivated",
                "Suspended"
            });

            comDepart.SelectedIndex = 0;
            comStatus.SelectedIndex = 0;

            textSerch.TextChanged += EmployeeFilterChanged;
            comDepart.SelectedIndexChanged += EmployeeFilterChanged;
            comStatus.SelectedIndexChanged += EmployeeFilterChanged;
            btnAddEmployee.Click += OpenAddEmployee;
            Load += Employee_Load;
        }

        private async void Employee_Load(object? sender, EventArgs e)
        {
            await LoadDepartmentsAsync();
            await LoadEmployeesAsync();
        }

        private async Task LoadDepartmentsAsync()
        {
            try
            {
                var departments = await apiClient.GetAllDepartmentsAsync();
                comDepart.Items.Clear();
                comDepart.Items.Add("All departments");

                foreach (DepartmentDto department in departments)
                {
                    comDepart.Items.Add(department.Name);
                }

                comDepart.SelectedIndex = 0;
            }
            catch (Exception)
            {
            }
        }

        private async Task LoadEmployeesAsync()
        {
            try
            {
                var employees = await apiClient.GetAllEmployeesAsync();
                dataGridView1.Rows.Clear();

                foreach (EmployeeDto employee in employees)
                {
                    int rowIndex = dataGridView1.Rows.Add(
                        employee.EmployeeCode,
                        employee.FullName,
                        employee.Gender,
                        employee.DepartmentName,
                        string.Empty,
                        string.Empty,
                        employee.Email,
                        string.Empty,
                        string.Empty);
                    dataGridView1.Rows[rowIndex].Tag = new[] { employee.DepartmentName, string.Empty };
                }
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load employees. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EmployeeFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textSerch.Text.Trim();
            string department = comDepart.SelectedItem?.ToString() ?? "All departments";
            string status = comStatus.SelectedItem?.ToString() ?? "All status";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string code = row.Cells[0].Value?.ToString() ?? string.Empty;
                string name = row.Cells[1].Value?.ToString() ?? string.Empty;
                string rowDepartment = row.Tag is string[] values ? values[0] : string.Empty;
                string rowStatus = row.Tag is string[] statusValues ? statusValues[1] : string.Empty;

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || code.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || name.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                bool matchesDepartment = department == "All departments" || rowDepartment == department;
                bool matchesStatus = status == "All status" || rowStatus == status;

                row.Visible = matchesSearch && matchesDepartment && matchesStatus;
            }
        }

        private async void OpenAddEmployee(object? sender, EventArgs e)
        {
            using AddEmployee addEmployee = new(apiClient);

            if (addEmployee.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            bool created = await apiClient.CreateEmployeeAsync(addEmployee.ToDto());

            if (created)
            {
                await LoadEmployeesAsync();
            }
            else
            {
                MessageBox.Show(this, "Unable to create the employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
