using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class AddEmployee : Form
    {
        private readonly ApiClient apiClient;

        public AddEmployee(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            comboBox1.Items.AddRange(new object[] { "Male", "Female" });
            comboBox1.SelectedIndex = 0;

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
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load departments.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
