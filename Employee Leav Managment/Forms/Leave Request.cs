using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Contracts;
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
                LeaveRequestStatus.Submitted,
                LeaveRequestStatus.Approved,
                LeaveRequestStatus.Rejected,
                LeaveRequestStatus.PendingClearance,
                LeaveRequestStatus.Completed,
                LeaveRequestStatus.Cancelled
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
            button3.Click += GenerateBalancesButton_Click;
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
                    balance.LeaveTypeName,
                    balance.Year,
                    balance.BaseDays,
                    balance.CarryDays,
                    balance.BonusDays,
                    balance.TotalDays,
                    balance.UsedDays,
                    balance.RemainingDays);
            }
        }

        private void LeaveRequestFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();
            string? selectedStatus = compStatus.SelectedItem?.ToString();
            string? selectedView = comboBox2.SelectedItem?.ToString();

            GridFilter.Apply(dataGridView1, row =>
            {
                string requestId = GridFilter.Cell(row, 0);
                string employeeName = GridFilter.Cell(row, 1);
                string employeeCode = GridFilter.Cell(row, 2);
                string status = GridFilter.Cell(row, 7);
                LeaveRequestRow? requestRow = row.Tag as LeaveRequestRow;
                string requestScope = requestRow?.Scope ?? string.Empty;

                bool matchesSearch = GridFilter.ContainsAny(searchText, requestId, employeeName, employeeCode);
                bool matchesStatus = selectedStatus == "All Status" || status == selectedStatus;
                bool matchesView = selectedView == "All Employee"
                    || selectedView == "My Request" && requestScope == "My Request";

                return matchesSearch && matchesStatus && matchesView;
            });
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

            GridFilter.Apply(dataGridView2, row => GridFilter.ContainsAny(searchText, GridFilter.Text(row)));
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

            GridFilter.Apply(dataGridView3, row => GridFilter.ContainsAny(searchText, GridFilter.Text(row)));
        }

        private async void GenerateBalancesButton_Click(object? sender, EventArgs e)
        {
            button3.Enabled = false;

            try
            {
                int? generatedCount = await apiClient.GenerateLeaveBalancesAsync();

                if (generatedCount is null)
                {
                    Ui.ShowError(this, "Unable to generate leave entitlements.");
                    return;
                }

                var balances = await apiClient.GetAllLeaveBalancesAsync();
                PopulateBalances(balances);
                EntitlementFilterChanged(null, EventArgs.Empty);
                Ui.ShowInfo(this, generatedCount.Value == 0
                    ? "Current-year entitlements are already up to date."
                    : $"Generated {generatedCount.Value} current-year entitlement(s).", "Entitlements");
            }
            catch (Exception)
            {
                Ui.ShowError(this, "Unable to generate leave entitlements. Is the API running?");
            }
            finally
            {
                button3.Enabled = true;
            }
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

                if (string.Equals(request.Status, LeaveRequestStatus.Cancelled, StringComparison.OrdinalIgnoreCase))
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
                    Status = LeaveRequestStatus.Cancelled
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
    }
}
