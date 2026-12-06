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
            dataGridView1.CellContentClick += EmployeeActionClicked;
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
                    string tenure = employee.HireDate.HasValue ? FormatTenure(employee.HireDate.Value) : "-";
                    int rowIndex = dataGridView1.Rows.Add(
                        employee.EmployeeCode,
                        employee.FullName,
                        employee.Gender,
                        employee.DepartmentName,
                        employee.JobTitle,
                        employee.HireDate?.ToString("dd/MM/yyyy") ?? "-",
                        employee.Email,
                        tenure,
                        employee.Status,
                        "View");
                    dataGridView1.Rows[rowIndex].Tag = employee;
                }
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load employees. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatTenure(DateTime hireDate)
        {
            DateTime now = DateTime.Today;
            int months = ((now.Year - hireDate.Year) * 12) + now.Month - hireDate.Month;
            if (now.Day < hireDate.Day)
            {
                months--;
            }

            if (months < 0)
            {
                return "-";
            }

            return $"{months / 12}y {months % 12}m";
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
                EmployeeDto? employee = row.Tag as EmployeeDto;
                string rowDepartment = employee?.DepartmentName ?? string.Empty;
                string rowStatus = employee?.Status ?? string.Empty;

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

        private void EmployeeActionClicked(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != action.Index)
            {
                return;
            }

            if (dataGridView1.Rows[e.RowIndex].Tag is not EmployeeDto employee)
            {
                return;
            }

            ContextMenuStrip menu = new();
            ToolStripMenuItem editItem = new("Edit");
            ToolStripMenuItem deleteItem = new("Delete");
            editItem.Click += async (_, _) => await EditEmployeeAsync(employee);
            deleteItem.Click += async (_, _) => await DeleteEmployeeAsync(employee);
            menu.Items.Add(editItem);
            menu.Items.Add(deleteItem);
            menu.Show(dataGridView1, dataGridView1.PointToClient(Cursor.Position));
        }

        private async Task EditEmployeeAsync(EmployeeDto employee)
        {
            using AddEmployee editEmployee = new(apiClient, employee);

            if (editEmployee.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            bool updated = await apiClient.UpdateEmployeeAsync(employee.Id, editEmployee.ToUpdateDto());

            if (updated)
            {
                await LoadEmployeesAsync();
            }
            else
            {
                MessageBox.Show(this, "Unable to update the employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DeleteEmployeeAsync(EmployeeDto employee)
        {
            DialogResult confirm = MessageBox.Show(this, $"Delete {employee.FullName}?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            bool deleted = await apiClient.DeleteEmployeeAsync(employee.Id);

            if (deleted)
            {
                await LoadEmployeesAsync();
            }
            else
            {
                MessageBox.Show(this, "Unable to delete the employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
