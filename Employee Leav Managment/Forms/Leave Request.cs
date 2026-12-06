using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Leave_Request : Form
    {
        private readonly ApiClient apiClient;
        private List<EmployeeDto> employees = new();
        private List<LeaveTypeDto> leaveTypes = new();

        public Leave_Request(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            compStatus.Items.Clear();
            compStatus.Items.AddRange(new object[]
            {
                "All Status",
                "Submitted",
                "Approved",
                "Rejected",
                "Pending Clearance",
                "Completed",
                "Cancelled"
            });

            compStatus.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;

            textBox1.TextChanged += LeaveRequestFilterChanged;
            compStatus.SelectedIndexChanged += LeaveRequestFilterChanged;
            comboBox2.SelectedIndexChanged += LeaveRequestFilterChanged;
            button1.Click += NewRequestButton_Click;
            dataGridView1.CellContentClick += LeaveRequestGrid_CellContentClick;

            textBox2.TextChanged += LeaveTypeFilterChanged;
            button2.Click += NewTypeButton_Click;

            textBox3.TextChanged += EntitlementFilterChanged;
            button3.Click += RefreshBalancesButton_Click;
        }

        private async Task LoadAsync()
        {
            employees = await apiClient.GetAllEmployeesAsync();
            leaveTypes = await apiClient.GetAllLeaveTypesAsync();
            var requests = await apiClient.GetAllLeaveRequestsAsync();
            var balances = await apiClient.GetAllLeaveBalancesAsync();

            PopulateRequests(requests);
            PopulateLeaveTypes();
            PopulateBalances(balances);
        }

        private void PopulateRequests(List<LeaveRequestDto> requests)
        {
            Dictionary<int, EmployeeDto> employeeById = employees.ToDictionary(employee => employee.Id);
            string currentName = apiClient.CurrentLogin?.EmployeeName ?? string.Empty;

            dataGridView1.Rows.Clear();

            foreach (LeaveRequestDto request in requests)
            {
                string employeeCode = employeeById.TryGetValue(request.EmployeeId, out EmployeeDto? employee)
                    ? employee.EmployeeCode
                    : string.Empty;

                int rowIndex = dataGridView1.Rows.Add(
                    request.RequestNumber,
                    request.EmployeeName,
                    employeeCode,
                    request.LeaveTypeName,
                    request.StartDate.ToString("dd/MM/yyyy"),
                    request.EndDate.ToString("dd/MM/yyyy"),
                    request.Days,
                    request.Status,
                    "Review");

                bool isMine = !string.IsNullOrEmpty(currentName)
                    && string.Equals(request.EmployeeName, currentName, StringComparison.OrdinalIgnoreCase);
                dataGridView1.Rows[rowIndex].Tag = new LeaveRequestRow
                {
                    RequestId = request.Id,
                    Scope = isMine ? "My Request" : "Other Request"
                };
            }
        }

        private void PopulateLeaveTypes()
        {
            dataGridView2.Rows.Clear();

            foreach (LeaveTypeDto leaveType in leaveTypes)
            {
                dataGridView2.Rows.Add(
                    leaveType.Code,
                    leaveType.Name,
                    leaveType.AnnualQuota,
                    leaveType.MinimumServiceMonths,
                    leaveType.ClearanceRequired ? "Yes" : "No",
                    "Edit");
            }
        }

        private void PopulateBalances(List<LeaveBalanceDto> balances)
        {
            Dictionary<int, EmployeeDto> employeeById = employees.ToDictionary(employee => employee.Id);
            dataGridView3.Rows.Clear();

            foreach (LeaveBalanceDto balance in balances)
            {
                string employeeCode = employeeById.TryGetValue(balance.EmployeeId, out EmployeeDto? employee)
                    ? employee.EmployeeCode
                    : string.Empty;
                string department = employee?.DepartmentName ?? string.Empty;

                dataGridView3.Rows.Add(
                    employeeCode,
                    balance.EmployeeName,
                    department,
                    balance.BaseDays,
                    balance.CarryDays,
                    balance.BonusDays,
                    balance.TotalDays,
                    balance.UsedDays);
            }
        }

        private void LeaveRequestFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();
            string? selectedStatus = compStatus.SelectedItem?.ToString();
            string? selectedView = comboBox2.SelectedItem?.ToString();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string requestId = row.Cells[0].Value?.ToString() ?? string.Empty;
                string employeeName = row.Cells[1].Value?.ToString() ?? string.Empty;
                string employeeCode = row.Cells[2].Value?.ToString() ?? string.Empty;
                string status = row.Cells[7].Value?.ToString() ?? string.Empty;
                LeaveRequestRow? requestRow = row.Tag as LeaveRequestRow;
                string requestScope = requestRow?.Scope ?? string.Empty;

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || requestId.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || employeeName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || employeeCode.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                bool matchesStatus = selectedStatus == "All Status" || status == selectedStatus;
                bool matchesView = selectedView == "All Employee"
                    || selectedView == "My Request" && requestScope == "My Request";

                row.Visible = matchesSearch && matchesStatus && matchesView;
            }
        }

        private async void NewRequestButton_Click(object? sender, EventArgs e)
        {
            using LeaveRequestDialog dialog = new(employees, leaveTypes);

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            bool created = await apiClient.CreateLeaveRequestAsync(new CreateLeaveRequestDto
            {
                EmployeeId = dialog.EmployeeId,
                LeaveTypeId = dialog.LeaveTypeId,
                StartDate = dialog.StartDate,
                EndDate = dialog.EndDate,
                Reason = dialog.Reason
            });

            if (created)
            {
                await LoadAsync();
            }
            else
            {
                Ui.ShowError(this, "Unable to create the leave request.");
            }
        }

        private void LeaveTypeFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox2.Text.Trim();

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || string.Join(" ", row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value?.ToString()))
                        .Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                row.Visible = matchesSearch;
            }
        }

        private async void NewTypeButton_Click(object? sender, EventArgs e)
        {
            using LeaveTypeDialog dialog = new();

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            bool created = await apiClient.CreateLeaveTypeAsync(new CreateLeaveTypeDto
            {
                Code = dialog.TypeCode,
                Name = dialog.LeaveType,
                AnnualQuota = dialog.AnnualQuota,
                MinimumServiceMonths = dialog.MinimumService,
                ClearanceRequired = dialog.ClearanceRequired
            });

            if (created)
            {
                leaveTypes = await apiClient.GetAllLeaveTypesAsync();
                PopulateLeaveTypes();
                LeaveTypeFilterChanged(null, EventArgs.Empty);
            }
            else
            {
                Ui.ShowError(this, "Unable to create the leave type.");
            }
        }

        private void EntitlementFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox3.Text.Trim();

            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || string.Join(" ", row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value?.ToString()))
                        .Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                row.Visible = matchesSearch;
            }
        }

        private async void RefreshBalancesButton_Click(object? sender, EventArgs e)
        {
            var balances = await apiClient.GetAllLeaveBalancesAsync();
            PopulateBalances(balances);
            EntitlementFilterChanged(null, EventArgs.Empty);
        }

        private async void Leave_Request_Load(object sender, EventArgs e)
        {
            dataGridView3.Location = new Point(8, 42);
            dataGridView3.Size = new Size(tabPage1.ClientSize.Width - 16, tabPage1.ClientSize.Height - 50);
            dataGridView3.Visible = true;
            dataGridView3.BringToFront();
            textBox3.BringToFront();
            button3.BringToFront();

            try
            {
                await LoadAsync();
            }
            catch (Exception)
            {
                Ui.ShowError(this, "Unable to load leave data. Is the API running?");
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private async void LeaveRequestGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (!string.Equals(dataGridView1.Columns[e.ColumnIndex].Name, "Column9", StringComparison.Ordinal))
            {
                return;
            }

            if (dataGridView1.Rows[e.RowIndex].Tag is not LeaveRequestRow requestRow)
            {
                return;
            }

            try
            {
                LeaveRequestDto? request = await apiClient.GetLeaveRequestByIdAsync(requestRow.RequestId);

                if (request is null)
                {
                    Ui.ShowWarning(this, "Leave request not found.", "Not found");
                    return;
                }

                using LeaveRequestReviewDialog dialog = new(request);

                if (dialog.ShowDialog(this) != DialogResult.OK || !dialog.ShouldCancel)
                {
                    return;
                }

                if (string.Equals(request.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                bool updated = await apiClient.UpdateLeaveRequestAsync(request.Id, new UpdateLeaveRequestDto
                {
                    EmployeeId = request.EmployeeId,
                    LeaveTypeId = request.LeaveTypeId,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    Reason = request.Reason,
                    Status = "Cancelled"
                });

                if (updated)
                {
                    await LoadAsync();
                    LeaveRequestFilterChanged(null, EventArgs.Empty);
                }
                else
                {
                    Ui.ShowError(this, "Unable to cancel the leave request.");
                }
            }
            catch (Exception)
            {
                Ui.ShowError(this, "Unable to open the leave request.");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private sealed class LeaveRequestRow
        {
            public int RequestId { get; set; }
            public string Scope { get; set; } = string.Empty;
        }

        private sealed class LeaveRequestReviewDialog : Form
        {
            public bool ShouldCancel { get; private set; }

            public LeaveRequestReviewDialog(LeaveRequestDto request)
            {
                Text = "Leave Request";
                ClientSize = new Size(460, 380);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                StartPosition = FormStartPosition.CenterParent;

                System.Text.StringBuilder info = new();
                info.AppendLine($"Request: {request.RequestNumber}");
                info.AppendLine($"Employee: {request.EmployeeName}");
                info.AppendLine($"Leave type: {request.LeaveTypeName}");
                info.AppendLine($"Dates: {request.StartDate:dd/MM/yyyy} - {request.EndDate:dd/MM/yyyy} ({request.Days} day(s))");
                info.AppendLine($"Status: {request.Status}");
                if (!string.IsNullOrWhiteSpace(request.Reason))
                {
                    info.AppendLine();
                    info.AppendLine("Reason:");
                    info.AppendLine(request.Reason);
                }

                TextBox infoTextBox = new()
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Location = new Point(20, 20),
                    Size = new Size(420, 280),
                    Text = info.ToString()
                };

                Button closeButton = new()
                {
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(255, 320),
                    Size = new Size(85, 32),
                    Text = "Close"
                };

                Button cancelRequestButton = new()
                {
                    Location = new Point(350, 320),
                    Size = new Size(90, 32),
                    Text = "Cancel Req",
                    Enabled = !string.Equals(request.Status, "Cancelled", StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(request.Status, "Completed", StringComparison.OrdinalIgnoreCase)
                };
                cancelRequestButton.Click += (_, _) =>
                {
                    DialogResult confirm = MessageBox.Show(this, "Cancel this leave request?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        ShouldCancel = true;
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                };

                Controls.Add(infoTextBox);
                Controls.Add(closeButton);
                Controls.Add(cancelRequestButton);
                AcceptButton = closeButton;
                CancelButton = closeButton;
            }
        }

        private sealed class LeaveTypeDialog : Form
        {
            private readonly TextBox typeCodeTextBox = new();
            private readonly TextBox leaveTypeTextBox = new();
            private readonly TextBox annualQuotaTextBox = new();
            private readonly TextBox minimumServiceTextBox = new();
            private readonly CheckBox clearanceCheckBox = new();

            public string TypeCode => typeCodeTextBox.Text.Trim();
            public string LeaveType => leaveTypeTextBox.Text.Trim();
            public int AnnualQuota => int.TryParse(annualQuotaTextBox.Text.Trim(), out int value) ? value : 0;
            public int MinimumService => int.TryParse(minimumServiceTextBox.Text.Trim(), out int value) ? value : 0;
            public bool ClearanceRequired => clearanceCheckBox.Checked;

            public LeaveTypeDialog()
            {
                Text = "New Leave Type";
                ClientSize = new Size(400, 280);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                StartPosition = FormStartPosition.CenterParent;

                AddField("Type code", typeCodeTextBox, 20);
                AddField("Leave type", leaveTypeTextBox, 60);
                AddField("Annual quota", annualQuotaTextBox, 100);
                AddField("Minimum service", minimumServiceTextBox, 140);

                clearanceCheckBox.AutoSize = true;
                clearanceCheckBox.Location = new Point(120, 180);
                clearanceCheckBox.Text = "Clearance required";
                Controls.Add(clearanceCheckBox);

                Button cancelButton = new() { DialogResult = DialogResult.Cancel, Location = new Point(215, 225), Size = new Size(75, 30), Text = "Cancel" };
                Button saveButton = new() { Location = new Point(300, 225), Size = new Size(75, 30), Text = "Save" };
                saveButton.Click += SaveButton_Click;
                Controls.Add(cancelButton);
                Controls.Add(saveButton);
                AcceptButton = saveButton;
                CancelButton = cancelButton;
            }

            private void AddField(string labelText, TextBox textBox, int top)
            {
                Controls.Add(new Label { AutoSize = true, Location = new Point(20, top + 5), Text = labelText });
                textBox.Location = new Point(120, top);
                textBox.Size = new Size(255, 27);
                Controls.Add(textBox);
            }

            private void SaveButton_Click(object? sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(TypeCode) || string.IsNullOrWhiteSpace(LeaveType)
                    || string.IsNullOrWhiteSpace(annualQuotaTextBox.Text) || string.IsNullOrWhiteSpace(minimumServiceTextBox.Text))
                {
                    MessageBox.Show(this, "Complete all leave type fields.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private sealed class LeaveRequestDialog : Form
        {
            private readonly ComboBox employeeComboBox = new();
            private readonly ComboBox leaveTypeComboBox = new();
            private readonly DateTimePicker startDatePicker = new();
            private readonly DateTimePicker endDatePicker = new();
            private readonly TextBox reasonTextBox = new();

            public int EmployeeId => employeeComboBox.SelectedValue is int id ? id : 0;
            public int LeaveTypeId => leaveTypeComboBox.SelectedValue is int id ? id : 0;
            public DateTime StartDate => startDatePicker.Value.Date;
            public DateTime EndDate => endDatePicker.Value.Date;
            public string Reason => reasonTextBox.Text.Trim();

            public LeaveRequestDialog(List<EmployeeDto> employees, List<LeaveTypeDto> leaveTypes)
            {
                Text = "New Leave Request";
                ClientSize = new Size(420, 330);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                StartPosition = FormStartPosition.CenterParent;

                employeeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                employeeComboBox.DisplayMember = "FullName";
                employeeComboBox.ValueMember = "Id";
                employeeComboBox.DataSource = employees;
                if (employees.Count > 0)
                {
                    employeeComboBox.SelectedIndex = 0;
                }

                leaveTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                leaveTypeComboBox.DisplayMember = "Name";
                leaveTypeComboBox.ValueMember = "Id";
                leaveTypeComboBox.DataSource = leaveTypes;
                if (leaveTypes.Count > 0)
                {
                    leaveTypeComboBox.SelectedIndex = 0;
                }

                startDatePicker.Format = DateTimePickerFormat.Short;
                endDatePicker.Format = DateTimePickerFormat.Short;
                endDatePicker.Value = DateTime.Today.AddDays(1);

                reasonTextBox.Multiline = true;
                reasonTextBox.ScrollBars = ScrollBars.Vertical;

                AddField("Employee", employeeComboBox, 20);
                AddField("Leave type", leaveTypeComboBox, 65);
                AddField("Start date", startDatePicker, 110);
                AddField("End date", endDatePicker, 155);
                AddField("Reason", reasonTextBox, 200);

                Button cancelButton = new()
                {
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(220, 275),
                    Size = new Size(80, 30),
                    Text = "Cancel"
                };
                Button submitButton = new()
                {
                    Location = new Point(310, 275),
                    Size = new Size(90, 30),
                    Text = "Submit"
                };
                submitButton.Click += SubmitButton_Click;

                Controls.Add(cancelButton);
                Controls.Add(submitButton);
                AcceptButton = submitButton;
                CancelButton = cancelButton;
            }

            private void AddField(string labelText, Control control, int top)
            {
                Controls.Add(new Label
                {
                    AutoSize = true,
                    Location = new Point(20, top + 5),
                    Text = labelText
                });

                control.Location = new Point(120, top);
                control.Size = new Size(280, labelText == "Reason" ? 60 : 27);
                Controls.Add(control);
            }

            private void SubmitButton_Click(object? sender, EventArgs e)
            {
                if (EmployeeId == 0 || LeaveTypeId == 0)
                {
                    MessageBox.Show(this, "Select an employee and a leave type.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (EndDate < StartDate)
                {
                    MessageBox.Show(this, "The end date must be on or after the start date.", "Invalid dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
