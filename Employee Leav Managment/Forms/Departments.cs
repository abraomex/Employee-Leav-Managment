using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Departments : Form
    {
        private readonly ApiClient apiClient;

        public Departments(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            textSerach.TextChanged += DepartmentSearchChanged;
            btnAddDept.Click += OpenAddDepartment;
            Load += Departments_Load;
        }

        private async void Departments_Load(object? sender, EventArgs e)
        {
            await LoadDepartmentsAsync();
        }

        private async Task LoadDepartmentsAsync()
        {
            try
            {
                var departments = await apiClient.GetAllDepartmentsAsync();
                dataGridView1.Rows.Clear();

                foreach (DepartmentDto department in departments)
                {
                    dataGridView1.Rows.Add(department.Code, department.Name, department.HeadName, department.ActivePersonnel, "View");
                }
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load departments. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DepartmentSearchChanged(object? sender, EventArgs e)
        {
            string searchText = textSerach.Text.Trim();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string code = row.Cells[0].Value?.ToString() ?? string.Empty;
                string name = row.Cells[1].Value?.ToString() ?? string.Empty;
                row.Visible = string.IsNullOrWhiteSpace(searchText)
                    || code.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || name.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
            }
        }

        private async void OpenAddDepartment(object? sender, EventArgs e)
        {
            using AddDepartmet addDepartment = new();

            if (addDepartment.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            bool created = await apiClient.CreateDepartmentAsync(new CreateDepartmentDto
            {
                Code = addDepartment.Code,
                Name = addDepartment.DepartmentName,
                HeadName = addDepartment.HeadName,
                ActivePersonnel = addDepartment.ActivePersonnel
            });

            if (created)
            {
                await LoadDepartmentsAsync();
            }
            else
            {
                MessageBox.Show(this, "Unable to create the department.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
