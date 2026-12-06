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
    public partial class Approvals : Form
    {
        private readonly ApiClient apiClient;
        private List<EmployeeDto> employees = new();

        public Approvals(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            compStatus.Items.AddRange(new object[]
            {
                "All status",
                "Approved",
                "Submitted",
                "Rejected",
                "Pending Clearance",
                "Completed"
            });

            compStatus.SelectedIndex = 0;

            textBox1.TextChanged += ApprovalFilterChanged;
            compStatus.SelectedIndexChanged += ApprovalFilterChanged;
            comboBox2.SelectedIndexChanged += ApprovalFilterChanged;
            dataGridView1.CellContentClick += ApprovalGrid_CellContentClick;
            Load += Approvals_Load;
        }

        private async void Approvals_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadApprovalsAsync();
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load approvals. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadApprovalsAsync()
        {
            employees = await apiClient.GetAllEmployeesAsync();
            var requests = await apiClient.GetAllLeaveRequestsAsync();
            var departments = await apiClient.GetAllDepartmentsAsync();
            Dictionary<int, EmployeeDto> employeeById = employees.ToDictionary(employee => employee.Id);

            comboBox2.Items.Clear();
            comboBox2.Items.Add("All departments");
            foreach (DepartmentDto department in departments)
            {
                comboBox2.Items.Add(department.Name);
            }
            comboBox2.SelectedIndex = 0;

            dataGridView1.Rows.Clear();

            foreach (LeaveRequestDto request in requests)
            {
                employeeById.TryGetValue(request.EmployeeId, out EmployeeDto? employee);
                string employeeCode = employee?.EmployeeCode ?? string.Empty;
                string department = employee?.DepartmentName ?? string.Empty;

                int rowIndex = dataGridView1.Rows.Add(
                    employeeCode,
                    request.EmployeeName,
                    request.LeaveTypeName,
                    $"{request.StartDate:dd/MM/yyyy} - {request.EndDate:dd/MM/yyyy}",
                    request.Days,
                    request.Status,
                    "Review");
                dataGridView1.Rows[rowIndex].Tag = new ApprovalRow { Request = request, Department = department };
            }
        }

        private void ApprovalFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();
            string? selectedStatus = compStatus.SelectedItem?.ToString();
            string? selectedDepartment = comboBox2.SelectedItem?.ToString();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string employeeCode = row.Cells[0].Value?.ToString() ?? string.Empty;
                string employeeName = row.Cells[1].Value?.ToString() ?? string.Empty;
                string status = row.Cells[5].Value?.ToString() ?? string.Empty;
                ApprovalRow? approvalRow = row.Tag as ApprovalRow;
                string department = approvalRow?.Department ?? string.Empty;

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || employeeCode.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || employeeName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                bool matchesStatus = selectedStatus == "All status" || status == selectedStatus;
                bool matchesDepartment = selectedDepartment == "All departments" || department == selectedDepartment;

                row.Visible = matchesSearch && matchesStatus && matchesDepartment;
            }
        }

        private async void ApprovalGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (!string.Equals(dataGridView1.Columns[e.ColumnIndex].Name, "Column7", StringComparison.Ordinal))
            {
                return;
            }

            if (dataGridView1.Rows[e.RowIndex].Tag is not ApprovalRow approvalRow)
            {
                return;
            }

            try
            {
                List<ApprovalDto> approvals = await apiClient.GetApprovalsByLeaveRequestIdAsync(approvalRow.Request.Id);
                using ApprovalReviewDialog dialog = new(apiClient, approvalRow.Request, approvals);

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadApprovalsAsync();
                    ApprovalFilterChanged(null, EventArgs.Empty);
                }
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to open the approval.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private sealed class ApprovalRow
        {
            public LeaveRequestDto Request { get; set; } = new();
            public string Department { get; set; } = string.Empty;
        }

        private sealed class ApprovalReviewDialog : Form
        {
            private readonly ApiClient apiClient;
            private readonly ApprovalDto? pending;
            private readonly ComboBox actionComboBox = new();
            private readonly TextBox commentTextBox = new();

            public ApprovalReviewDialog(ApiClient apiClient, LeaveRequestDto request, List<ApprovalDto> approvals)
            {
                this.apiClient = apiClient;

                pending = approvals
                    .Where(item => string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(item => item.StepNumber)
                    .FirstOrDefault();

                Text = "Review Leave Request";
                ClientSize = new Size(500, 430);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                StartPosition = FormStartPosition.CenterParent;

                StringBuilder info = new();
                info.AppendLine($"Request: {request.RequestNumber}");
                info.AppendLine($"Employee: {request.EmployeeName}");
                info.AppendLine($"Leave type: {request.LeaveTypeName}");
                info.AppendLine($"Dates: {request.StartDate:dd/MM/yyyy} - {request.EndDate:dd/MM/yyyy} ({request.Days} day(s))");
                info.AppendLine($"Status: {request.Status}");
                if (!string.IsNullOrWhiteSpace(request.Reason))
                {
                    info.AppendLine($"Reason: {request.Reason}");
                }

                info.AppendLine();
                info.AppendLine("Approval steps:");

                if (approvals.Count == 0)
                {
                    info.AppendLine("  No approval steps required for this leave type.");
                }
                else
                {
                    foreach (ApprovalDto approval in approvals.OrderBy(item => item.StepNumber))
                    {
                        string stepName = string.IsNullOrWhiteSpace(approval.StepName)
                            ? $"Step {approval.StepNumber}"
                            : approval.StepName;
                        string approver = string.IsNullOrWhiteSpace(approval.ApproverName)
                            ? string.Empty
                            : $" - {approval.ApproverName}";
                        info.AppendLine($"  {approval.StepNumber}. {stepName}: {approval.Status}{approver}");
                    }
                }

                TextBox infoTextBox = new()
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Location = new Point(20, 20),
                    Size = new Size(460, 220),
                    Text = info.ToString()
                };

                Label actionLabel = new() { AutoSize = true, Location = new Point(20, 258), Text = "Decision" };
                actionComboBox.Location = new Point(140, 254);
                actionComboBox.Size = new Size(160, 27);
                actionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                actionComboBox.Items.AddRange(new object[] { "Approve", "Reject" });
                actionComboBox.SelectedIndex = 0;
                actionComboBox.Enabled = pending is not null;

                Label commentLabel = new() { AutoSize = true, Location = new Point(20, 298), Text = "Comment" };
                commentTextBox.Location = new Point(140, 294);
                commentTextBox.Size = new Size(340, 60);
                commentTextBox.Multiline = true;
                commentTextBox.ScrollBars = ScrollBars.Vertical;
                commentTextBox.Enabled = pending is not null;

                Button cancelButton = new()
                {
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(290, 372),
                    Size = new Size(85, 32),
                    Text = "Close"
                };

                Button saveButton = new()
                {
                    Location = new Point(385, 372),
                    Size = new Size(95, 32),
                    Text = "Save",
                    Enabled = pending is not null
                };
                saveButton.Click += SaveButton_Click;

                Controls.Add(infoTextBox);
                Controls.Add(actionLabel);
                Controls.Add(actionComboBox);
                Controls.Add(commentLabel);
                Controls.Add(commentTextBox);
                Controls.Add(cancelButton);
                Controls.Add(saveButton);

                AcceptButton = saveButton;
                CancelButton = cancelButton;
            }

            private async void SaveButton_Click(object? sender, EventArgs e)
            {
                if (pending is null)
                {
                    return;
                }

                string status = actionComboBox.SelectedIndex == 1 ? "Rejected" : "Approved";

                bool updated = await apiClient.UpdateApprovalAsync(pending.Id, new UpdateApprovalDto
                {
                    Status = status,
                    Comments = commentTextBox.Text.Trim(),
                    ApproverId = apiClient.CurrentLogin?.UserId
                });

                if (updated)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(this, "Unable to save the approval decision.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
