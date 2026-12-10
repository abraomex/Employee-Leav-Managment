using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Contracts;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class AddEmployee : Form
    {
        private readonly ApiClient apiClient;
        private readonly EmployeeDto? employee;

        public AddEmployee(ApiClient apiClient, EmployeeDto? employee = null)
        {
            this.apiClient = apiClient;
            this.employee = employee;
            InitializeComponent();

            comboBox1.Items.AddRange(new object[] { "Male", "Female" });
            comboBox1.SelectedIndex = 0;

            if (employee != null)
            {
                Text = "Edit Employee";
                lblTitle.Text = "Edit Employee";
                btnAddEmployee.Text = "Save Changes";
            }

            btnAddEmployee.Click += SaveEmployee;
            btnCancel.Click += CloseForm;
            Load += AddEmployee_Load;
        }

        private async void AddEmployee_Load(object? sender, EventArgs e)
        {
            try
            {
                var departments = await apiClient.GetAllDepartmentsAsync();
                comboBox2.DataSource = departments;
                comboBox2.DisplayMember = "Name";
                comboBox2.ValueMember = "Id";

                if (employee != null)
                {
                    FillFromEmployee(employee);
                }
            }
            catch (Exception)
            {
                Ui.ShowError(this, "Unable to load departments.");
            }
        }

        private void FillFromEmployee(EmployeeDto employee)
        {
            textBox1.Text = employee.EmployeeCode;

            string[] nameParts = employee.FullName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            textBox2.Text = nameParts.Length > 0 ? nameParts[0] : string.Empty;
            textBox3.Text = nameParts.Length > 1 ? nameParts[1] : string.Empty;

            textBox4.Text = employee.Email;
            textBox7.Text = employee.PhoneNumber;
            textBox6.Text = employee.JobTitle;

            comboBox1.SelectedItem = employee.Gender;
            if (comboBox1.SelectedIndex < 0)
            {
                comboBox1.SelectedIndex = 0;
            }

            dateTimePicker1.Value = employee.HireDate ?? DateTime.Today;
            comboBox2.SelectedValue = employee.DepartmentId;
        }

        public CreateEmployeeDto ToDto()
        {
            return new CreateEmployeeDto
            {
                EmployeeCode = textBox1.Text.Trim(),
                FullName = $"{textBox2.Text.Trim()} {textBox3.Text.Trim()}".Trim(),
                Gender = comboBox1.SelectedItem?.ToString() ?? string.Empty,
                Email = textBox4.Text.Trim(),
                PhoneNumber = textBox7.Text.Trim(),
                JobTitle = textBox6.Text.Trim(),
                HireDate = dateTimePicker1.Value.Date,
                Status = employee?.Status ?? EmployeeStatus.Active,
                DepartmentId = comboBox2.SelectedValue is int departmentId ? departmentId : 0
            };
        }

        public UpdateEmployeeDto ToUpdateDto()
        {
            return new UpdateEmployeeDto
            {
                EmployeeCode = textBox1.Text.Trim(),
                FullName = $"{textBox2.Text.Trim()} {textBox3.Text.Trim()}".Trim(),
                Gender = comboBox1.SelectedItem?.ToString() ?? string.Empty,
                Email = textBox4.Text.Trim(),
                PhoneNumber = textBox7.Text.Trim(),
                JobTitle = textBox6.Text.Trim(),
                HireDate = dateTimePicker1.Value.Date,
                Status = employee?.Status ?? EmployeeStatus.Active,
                DepartmentId = comboBox2.SelectedValue is int departmentId ? departmentId : 0
            };
        }

        private void SaveEmployee(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)
                || string.IsNullOrWhiteSpace(textBox2.Text)
                || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show(this, "Employee code, first name and email are required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CloseForm(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
