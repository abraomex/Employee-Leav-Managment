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
                    dataGridView1.Rows.Add(department.Code, department.Name, department.ManagerEmployeeName, department.EmployeeCount, "View");
                }
            }
            catch (Exception)
            {
                Ui.ShowError(this, "Unable to load departments. Is the API running?");
            }
        }

        private void DepartmentSearchChanged(object? sender, EventArgs e)
        {
            string searchText = textSerach.Text.Trim();

            GridFilter.Apply(dataGridView1, row =>
                GridFilter.ContainsAny(searchText, GridFilter.Cell(row, 0), GridFilter.Cell(row, 1)));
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
                Name = addDepartment.DepartmentName
            });

            if (created)
            {
                await LoadDepartmentsAsync();
            }
            else
            {
                Ui.ShowError(this, "Unable to create the department.");
            }
        }
    }
}
