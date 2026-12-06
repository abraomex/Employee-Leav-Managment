using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Reports : Form
    {
        private readonly ApiClient apiClient;

        public Reports(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            comboBox2.SelectedIndex = 0;

            textBox1.TextChanged += ReportFilterChanged;
            compStatus.SelectedIndexChanged += ReportFilterChanged;
            comboBox2.SelectedIndexChanged += ReportFilterChanged;
            comboBox1.SelectedIndexChanged += ReportFilterChanged;
            button1.Click += ExportButton_Click;
            Load += Reports_Load;
        }

        private async void Reports_Load(object? sender, EventArgs e)
        {
            try
            {
                await LoadReportsAsync();
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load report data. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadReportsAsync()
        {
            var employees = await apiClient.GetAllEmployeesAsync();
            var balances = await apiClient.GetAllLeaveBalancesAsync();
            var leaveTypes = await apiClient.GetAllLeaveTypesAsync();
            Dictionary<int, EmployeeDto> employeeById = employees.ToDictionary(employee => employee.Id);

            compStatus.Items.Clear();
            compStatus.Items.Add("All departments");
            foreach (string department in employees
                .Select(employee => employee.DepartmentName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .OrderBy(name => name))
            {
                compStatus.Items.Add(department);
            }
            compStatus.SelectedIndex = 0;

            comboBox1.Items.Clear();
            comboBox1.Items.Add("All Leave Types");
            foreach (string leaveType in leaveTypes.Select(leaveType => leaveType.Name))
            {
                comboBox1.Items.Add(leaveType);
            }
            comboBox1.SelectedIndex = 0;

            dataGridView3.Rows.Clear();

            foreach (LeaveBalanceDto balance in balances)
            {
                employeeById.TryGetValue(balance.EmployeeId, out EmployeeDto? employee);
                string utilization = balance.TotalDays > 0
                    ? $"{Math.Round(balance.UsedDays * 100.0 / balance.TotalDays)}%"
                    : "0%";

                dataGridView3.Rows.Add(
                    employee?.EmployeeCode ?? string.Empty,
                    balance.EmployeeName,
                    employee?.Gender ?? string.Empty,
                    employee?.DepartmentName ?? string.Empty,
                    balance.LeaveTypeName,
                    balance.BaseDays,
                    balance.CarryDays,
                    balance.BonusDays,
                    balance.TotalDays,
                    balance.UsedDays,
                    utilization);
            }
        }

        private void ReportFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();
            string? selectedDepartment = compStatus.SelectedItem?.ToString();
            string? selectedGender = comboBox2.SelectedItem?.ToString();
            string? selectedLeaveType = comboBox1.SelectedItem?.ToString();

            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string employeeCode = row.Cells[0].Value?.ToString() ?? string.Empty;
                string employeeName = row.Cells[1].Value?.ToString() ?? string.Empty;
                string gender = row.Cells[2].Value?.ToString() ?? string.Empty;
                string department = row.Cells[3].Value?.ToString() ?? string.Empty;
                string leaveType = row.Cells[4].Value?.ToString() ?? string.Empty;

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || employeeCode.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || employeeName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                bool matchesDepartment = selectedDepartment == "All departments" || department == selectedDepartment;
                bool matchesGender = selectedGender == "All" || gender == selectedGender;
                bool matchesLeaveType = selectedLeaveType == "All Leave Types" || leaveType == selectedLeaveType;

                row.Visible = matchesSearch && matchesDepartment && matchesGender && matchesLeaveType;
            }
        }

        private void ExportButton_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog saveFileDialog = new()
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = "leave-report.csv",
                Title = "Export Leave Report"
            };

            if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            StringBuilder csv = new();
            csv.AppendLine(string.Join(",", dataGridView3.Columns.Cast<DataGridViewColumn>().Select(column => EscapeCsv(column.HeaderText))));

            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.IsNewRow || !row.Visible)
                {
                    continue;
                }

                csv.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(cell => EscapeCsv(cell.Value?.ToString() ?? string.Empty))));
            }

            File.WriteAllText(saveFileDialog.FileName, csv.ToString(), Encoding.UTF8);
            MessageBox.Show(this, "The visible report rows were exported successfully.", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EscapeCsv(string value)
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }
}
