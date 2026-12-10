using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Configration : Form
    {
        private readonly ApiClient apiClient;

        private List<LeaveTypeDto> leaveTypes = new();
        private List<SettingDto> leaveSettings = new();
        private List<SettingDto> approvalSettings = new();
        private List<SettingDto> clearanceSettings = new();
        private List<RoleDto> roles = new();
        private List<ApprovalWorkflowDto> workflows = new();
        private List<DepartmentDto> departments = new();
        private List<ClearanceDepartmentDto> clearanceDepartmentsData = new();

        public Configration(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            sequentialApproval.Checked = true;
            sequentialClearance.Checked = true;

            addApprover.Click += AddApproverStep;
            moveUp.Click += MoveApproverUp;
            moveDown.Click += MoveApproverDown;
            addDepartment.Click += AddClearanceDepartment;
            addItem.Click += AddClearanceItem;

            leaveCategory.SelectedIndexChanged += LeaveCategoryChanged;
            clearanceDepartments.SelectedIndexChanged += ClearanceDepartmentSelected;

            saveLeave.Click += SaveLeaveSettings;
            saveApproval.Click += SaveApprovalSettings;
            saveClearance.Click += SaveClearanceSettings;

            Load += Configration_Load;
        }

        private LeaveTypeDto? SelectedLeaveType =>
            leaveCategory.SelectedIndex >= 0 && leaveCategory.SelectedIndex < leaveTypes.Count
                ? leaveTypes[leaveCategory.SelectedIndex]
                : null;

        private async void Configration_Load(object? sender, EventArgs e)
        {
            try
            {
                await LoadAsync();
            }
            catch (Exception)
            {
                Ui.ShowError(this, "Unable to load configuration. Is the API running?");
            }
        }

        private async Task LoadAsync()
        {
            leaveTypes = await apiClient.GetAllLeaveTypesAsync();
            roles = await apiClient.GetAllRolesAsync();
            departments = await apiClient.GetAllDepartmentsAsync();
            leaveSettings = await apiClient.GetSettingsAsync("Leave");
            approvalSettings = await apiClient.GetSettingsAsync("Approval");
            clearanceSettings = await apiClient.GetSettingsAsync("Clearance");
            workflows = await apiClient.GetAllApprovalWorkflowsAsync();
            clearanceDepartmentsData = await apiClient.GetAllClearanceDepartmentsAsync();

            approverRole.Items.Clear();
            approverRole.Items.AddRange(roles.Select(role => (object)role.Name).ToArray());

            clearanceDepartment.Items.Clear();
            clearanceDepartment.Items.AddRange(departments.Select(department => (object)department.Name).ToArray());

            leaveCategory.Items.Clear();
            leaveCategory.Items.AddRange(leaveTypes.Select(leaveType => (object)leaveType.Name).ToArray());

            if (leaveCategory.Items.Count > 0)
            {
                leaveCategory.SelectedIndex = 0;
            }

            if (approverRole.Items.Count > 0)
            {
                approverRole.SelectedIndex = 0;
            }

            if (clearanceDepartment.Items.Count > 0)
            {
                clearanceDepartment.SelectedIndex = 0;
            }

            LoadApprovalOptions();
            LoadClearanceOptions();
            LoadClearanceDepartments();
        }

        private async Task UpsertSettingAsync(string category, string name, string value)
        {
            var settings = await apiClient.GetSettingsAsync(category);
            SettingDto? existing = settings.FirstOrDefault(setting => setting.Name == name);

            if (existing is null)
            {
                await apiClient.CreateSettingAsync(category, new SettingInputDto { Name = name, Value = value });
            }
            else
            {
                await apiClient.UpdateSettingAsync(existing.Id, new SettingInputDto { Name = name, Value = value });
            }
        }

        private static bool IsTrue(List<SettingDto> settings, string name)
        {
            return settings.Any(setting => setting.Name == name
                && string.Equals(setting.Value, "true", StringComparison.OrdinalIgnoreCase));
        }

        private static string ToValue(bool value)
        {
            return value ? "true" : "false";
        }
    }
}
