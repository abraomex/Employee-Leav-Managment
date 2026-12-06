using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Clearance_desk : Form
    {
        private readonly ApiClient apiClient;
        private string currentName = string.Empty;
        private string currentDepartment = string.Empty;

        public Clearance_desk(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            compStatus.Items.Clear();
            compStatus.Items.AddRange(new object[]
            {
                "All Clearance",
                "Pending Clearance",
                "Completed"
            });

            compStatus.SelectedIndex = 0;
            comboBox1.SelectedIndex = 0;

            textBox1.TextChanged += ClearanceFilterChanged;
            compStatus.SelectedIndexChanged += ClearanceFilterChanged;
            comboBox1.SelectedIndexChanged += ClearanceFilterChanged;
            dataGridView1.CellContentClick += ClearanceGrid_CellContentClick;
            Load += Clearance_desk_Load;
        }

        private async void Clearance_desk_Load(object? sender, EventArgs e)
        {
            try
            {
                await LoadClearancesAsync();
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load clearances. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadClearancesAsync()
        {
            var clearances = await apiClient.GetAllClearancesAsync();
            var requests = await apiClient.GetAllLeaveRequestsAsync();
            var employees = await apiClient.GetAllEmployeesAsync();

            Dictionary<int, LeaveRequestDto> requestById = requests.ToDictionary(request => request.Id);
            Dictionary<int, EmployeeDto> employeeById = employees.ToDictionary(employee => employee.Id);

            currentName = apiClient.CurrentLogin?.EmployeeName ?? string.Empty;
            currentDepartment = employees
                .FirstOrDefault(employee => string.Equals(employee.FullName, currentName, StringComparison.OrdinalIgnoreCase))
                ?.DepartmentName ?? string.Empty;

            dataGridView1.Rows.Clear();

            foreach (ClearanceDto clearance in clearances)
            {
                requestById.TryGetValue(clearance.LeaveRequestId, out LeaveRequestDto? request);

                EmployeeDto? employee = null;
                if (request != null)
                {
                    employeeById.TryGetValue(request.EmployeeId, out employee);
                }

                string studyPeriod = request != null
                    ? $"{request.StartDate:dd/MM/yyyy} - {request.EndDate:dd/MM/yyyy}"
                    : string.Empty;

                int rowIndex = dataGridView1.Rows.Add(
                    clearance.ClearanceNumber,
                    clearance.EmployeeName,
                    employee?.EmployeeCode ?? string.Empty,
                    employee?.DepartmentName ?? string.Empty,
                    request?.LeaveTypeName ?? string.Empty,
                    studyPeriod,
                    request?.Days ?? 0,
                    clearance.ClearanceDepartmentName,
                    clearance.Status,
                    "Review");
                dataGridView1.Rows[rowIndex].Tag = new ClearanceRow
                {
                    Clearance = clearance,
                    Department = employee?.DepartmentName ?? string.Empty
                };
            }
        }

        private void ClearanceFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();
            string? selectedStatus = compStatus.SelectedItem?.ToString();
            string? selectedView = comboBox1.SelectedItem?.ToString();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string clearanceId = row.Cells[0].Value?.ToString() ?? string.Empty;
                string name = row.Cells[1].Value?.ToString() ?? string.Empty;
                string employeeCode = row.Cells[2].Value?.ToString() ?? string.Empty;
                string status = row.Cells[8].Value?.ToString() ?? string.Empty;
                ClearanceRow? clearanceRow = row.Tag as ClearanceRow;
                string department = clearanceRow?.Department ?? string.Empty;

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || clearanceId.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || name.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || employeeCode.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                bool matchesStatus = selectedStatus == "All Clearance" || status == selectedStatus;
                bool matchesView = selectedView == "All Employee"
                    || selectedView == "My Department" && string.Equals(department, currentDepartment, StringComparison.OrdinalIgnoreCase)
                    || selectedView == "My Clearance" && string.Equals(name, currentName, StringComparison.OrdinalIgnoreCase);

                row.Visible = matchesSearch && matchesStatus && matchesView;
            }
        }

        private async void ClearanceGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (!string.Equals(dataGridView1.Columns[e.ColumnIndex].Name, "Column10", StringComparison.Ordinal))
            {
                return;
            }

            if (dataGridView1.Rows[e.RowIndex].Tag is not ClearanceRow clearanceRow)
            {
                return;
            }

            try
            {
                using ClearanceReviewDialog dialog = new(apiClient, clearanceRow.Clearance);

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadClearancesAsync();
                    ClearanceFilterChanged(null, EventArgs.Empty);
                }
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to open the clearance.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class ClearanceRow
        {
            public ClearanceDto Clearance { get; set; } = new();
            public string Department { get; set; } = string.Empty;
        }

        private sealed class ClearanceReviewDialog : Form
        {
            private readonly ApiClient apiClient;
            private readonly ClearanceDto clearance;
            private readonly ComboBox statusComboBox = new();
            private readonly TextBox commentTextBox = new();

            public ClearanceReviewDialog(ApiClient apiClient, ClearanceDto clearance)
            {
                this.apiClient = apiClient;
                this.clearance = clearance;

                Text = "Review Clearance";
                ClientSize = new Size(460, 360);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                StartPosition = FormStartPosition.CenterParent;

                StringBuilder info = new();
                info.AppendLine($"Clearance: {clearance.ClearanceNumber}");
                info.AppendLine($"Employee: {clearance.EmployeeName}");
                info.AppendLine($"Department: {clearance.ClearanceDepartmentName}");
                info.AppendLine($"Current status: {clearance.Status}");
                if (!string.IsNullOrWhiteSpace(clearance.Comments))
                {
                    info.AppendLine($"Comments: {clearance.Comments}");
                }

                TextBox infoTextBox = new()
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Location = new Point(20, 20),
                    Size = new Size(420, 140),
                    Text = info.ToString()
                };

                Label statusLabel = new() { AutoSize = true, Location = new Point(20, 178), Text = "Status" };
                statusComboBox.Location = new Point(120, 174);
                statusComboBox.Size = new Size(200, 27);
                statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                statusComboBox.Items.AddRange(new object[] { "Pending Clearance", "Completed" });
                statusComboBox.SelectedItem = clearance.Status == "Completed" ? "Completed" : "Pending Clearance";

                Label commentLabel = new() { AutoSize = true, Location = new Point(20, 218), Text = "Comment" };
                commentTextBox.Location = new Point(120, 214);
                commentTextBox.Size = new Size(320, 60);
                commentTextBox.Multiline = true;
                commentTextBox.ScrollBars = ScrollBars.Vertical;
                commentTextBox.Text = clearance.Comments;

                Button cancelButton = new()
                {
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(250, 300),
                    Size = new Size(85, 32),
                    Text = "Cancel"
                };

                Button saveButton = new()
                {
                    Location = new Point(345, 300),
                    Size = new Size(95, 32),
                    Text = "Save"
                };
                saveButton.Click += SaveButton_Click;

                Controls.Add(infoTextBox);
                Controls.Add(statusLabel);
                Controls.Add(statusComboBox);
                Controls.Add(commentLabel);
                Controls.Add(commentTextBox);
                Controls.Add(cancelButton);
                Controls.Add(saveButton);

                AcceptButton = saveButton;
                CancelButton = cancelButton;
            }

            private async void SaveButton_Click(object? sender, EventArgs e)
            {
                string status = statusComboBox.SelectedItem?.ToString() ?? "Pending Clearance";

                bool updated = await apiClient.UpdateClearanceAsync(clearance.Id, new UpdateClearanceDto
                {
                    Status = status,
                    Comments = commentTextBox.Text.Trim(),
                    CompletedByUserId = status == "Completed" ? apiClient.CurrentLogin?.UserId : null
                });

                if (updated)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(this, "Unable to save the clearance.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
