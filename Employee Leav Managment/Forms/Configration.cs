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

        private async void Configration_Load(object? sender, EventArgs e)
        {
            try
            {
                await LoadAsync();
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load configuration. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // ================= LEAVE SETTINGS =================

        private LeaveTypeDto? SelectedLeaveType =>
            leaveCategory.SelectedIndex >= 0 && leaveCategory.SelectedIndex < leaveTypes.Count
                ? leaveTypes[leaveCategory.SelectedIndex]
                : null;

        private void LeaveCategoryChanged(object? sender, EventArgs e)
        {
            LeaveTypeDto? leaveType = SelectedLeaveType;

            if (leaveType is null)
            {
                return;
            }

            requireClearance.Checked = leaveType.ClearanceRequired;
            requireAttachment.Checked = IsTrue(leaveSettings, $"{leaveType.Code}.RequireAttachment");
            allowCarryOver.Checked = IsTrue(leaveSettings, $"{leaveType.Code}.AllowCarryOver");

            LoadApprovalSteps(leaveType);
            stepsLabel.Text = $"Approver steps - {leaveType.Name}";
        }

        private async void SaveLeaveSettings(object? sender, EventArgs e)
        {
            LeaveTypeDto? leaveType = SelectedLeaveType;

            if (leaveType is null)
            {
                return;
            }

            bool updated = await apiClient.UpdateLeaveTypeAsync(leaveType.Id, new UpdateLeaveTypeDto
            {
                Code = leaveType.Code,
                Name = leaveType.Name,
                AnnualQuota = leaveType.AnnualQuota,
                MinimumServiceMonths = leaveType.MinimumServiceMonths,
                ClearanceRequired = requireClearance.Checked
            });

            await UpsertSettingAsync("Leave", $"{leaveType.Code}.RequireAttachment", ToValue(requireAttachment.Checked));
            await UpsertSettingAsync("Leave", $"{leaveType.Code}.AllowCarryOver", ToValue(allowCarryOver.Checked));

            leaveType.ClearanceRequired = requireClearance.Checked;
            leaveSettings = await apiClient.GetSettingsAsync("Leave");

            MessageBox.Show(this, updated ? "Leave settings saved." : "Unable to save leave settings.", "Configuration", MessageBoxButtons.OK, updated ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        // ================= APPROVAL WORKFLOW =================

        private void LoadApprovalOptions()
        {
            bool sequential = !approvalSettings.Any(setting => setting.Name == "SequentialApproval"
                && string.Equals(setting.Value, "false", StringComparison.OrdinalIgnoreCase));

            sequentialApproval.Checked = sequential;
            parallelApproval.Checked = !sequential;
            bypassApproval.Checked = IsTrue(approvalSettings, "AllowBypass");
        }

        private void LoadApprovalSteps(LeaveTypeDto leaveType)
        {
            approverSteps.Items.Clear();

            ApprovalWorkflowDto? workflow = workflows.FirstOrDefault(item => item.LeaveTypeId == leaveType.Id);

            if (workflow is null)
            {
                return;
            }

            foreach (ApprovalStepDto step in workflow.Steps.OrderBy(step => step.StepNumber))
            {
                approverSteps.Items.Add(step.RoleName);
            }
        }

        private void AddApproverStep(object? sender, EventArgs e)
        {
            if (approverRole.SelectedItem is string roleName && !string.IsNullOrWhiteSpace(roleName))
            {
                approverSteps.Items.Add(roleName);
            }
        }

        private void MoveApproverUp(object? sender, EventArgs e)
        {
            MoveApprover(-1);
        }

        private void MoveApproverDown(object? sender, EventArgs e)
        {
            MoveApprover(1);
        }

        private void MoveApprover(int direction)
        {
            int index = approverSteps.SelectedIndex;
            int newIndex = index + direction;

            if (index < 0 || newIndex < 0 || newIndex >= approverSteps.Items.Count)
            {
                return;
            }

            object item = approverSteps.Items[index];
            approverSteps.Items.RemoveAt(index);
            approverSteps.Items.Insert(newIndex, item);
            approverSteps.SelectedIndex = newIndex;
        }

        private async void SaveApprovalSettings(object? sender, EventArgs e)
        {
            LeaveTypeDto? leaveType = SelectedLeaveType;

            if (leaveType is null)
            {
                MessageBox.Show(this, "Select a leave category first.", "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ApprovalWorkflowDto? workflow = workflows.FirstOrDefault(item => item.LeaveTypeId == leaveType.Id);

            if (workflow is null)
            {
                bool created = await apiClient.CreateApprovalWorkflowAsync(new CreateApprovalWorkflowDto
                {
                    Name = $"{leaveType.Name} Approval",
                    LeaveTypeId = leaveType.Id
                });

                if (!created)
                {
                    MessageBox.Show(this, "Unable to create the approval workflow.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                workflows = await apiClient.GetAllApprovalWorkflowsAsync();
                workflow = workflows.FirstOrDefault(item => item.LeaveTypeId == leaveType.Id);
            }

            if (workflow is null)
            {
                MessageBox.Show(this, "Unable to locate the approval workflow.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var existingSteps = await apiClient.GetApprovalStepsByWorkflowAsync(workflow.Id);

            foreach (ApprovalStepDto step in existingSteps)
            {
                await apiClient.DeleteApprovalStepAsync(step.Id);
            }

            int stepNumber = 1;

            foreach (string roleName in approverSteps.Items.Cast<string>())
            {
                RoleDto? role = roles.FirstOrDefault(item => string.Equals(item.Name, roleName, StringComparison.OrdinalIgnoreCase));

                if (role is null)
                {
                    continue;
                }

                await apiClient.CreateApprovalStepAsync(new CreateApprovalStepDto
                {
                    ApprovalWorkflowId = workflow.Id,
                    StepNumber = stepNumber,
                    Name = roleName,
                    RoleId = role.Id
                });

                stepNumber++;
            }

            await UpsertSettingAsync("Approval", "SequentialApproval", ToValue(sequentialApproval.Checked));
            await UpsertSettingAsync("Approval", "AllowBypass", ToValue(bypassApproval.Checked));

            approvalSettings = await apiClient.GetSettingsAsync("Approval");
            workflows = await apiClient.GetAllApprovalWorkflowsAsync();

            MessageBox.Show(this, "Approval workflow saved.", "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ================= CLEARANCE SETTINGS =================

        private void LoadClearanceOptions()
        {
            bool sequential = !clearanceSettings.Any(setting => setting.Name == "SequentialClearance"
                && string.Equals(setting.Value, "false", StringComparison.OrdinalIgnoreCase));

            sequentialClearance.Checked = sequential;
            parallelClearance.Checked = !sequential;
            bypassClearance.Checked = IsTrue(clearanceSettings, "AllowBypass");
        }

        private void LoadClearanceDepartments()
        {
            clearanceDepartments.Items.Clear();

            foreach (ClearanceDepartmentDto department in clearanceDepartmentsData)
            {
                clearanceDepartments.Items.Add(department.DepartmentName);
            }

            clearanceItems.Items.Clear();
        }

        private ClearanceDepartmentDto? SelectedClearanceDepartment =>
            clearanceDepartments.SelectedIndex >= 0 && clearanceDepartments.SelectedIndex < clearanceDepartmentsData.Count
                ? clearanceDepartmentsData[clearanceDepartments.SelectedIndex]
                : null;

        private void ClearanceDepartmentSelected(object? sender, EventArgs e)
        {
            clearanceItems.Items.Clear();
            ClearanceDepartmentDto? selected = SelectedClearanceDepartment;

            if (selected is null)
            {
                return;
            }

            foreach (ClearanceItemDto item in selected.Items)
            {
                clearanceItems.Items.Add(item.Name);
            }
        }

        private async void AddClearanceDepartment(object? sender, EventArgs e)
        {
            if (clearanceDepartment.SelectedIndex < 0 || clearanceDepartment.SelectedIndex >= departments.Count)
            {
                return;
            }

            DepartmentDto department = departments[clearanceDepartment.SelectedIndex];
            bool created = await apiClient.CreateClearanceDepartmentAsync(new CreateClearanceDepartmentDto
            {
                DepartmentId = department.Id
            });

            if (!created)
            {
                MessageBox.Show(this, "Unable to add the clearance department. It may already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clearanceDepartmentsData = await apiClient.GetAllClearanceDepartmentsAsync();
            LoadClearanceDepartments();
        }

        private async void AddClearanceItem(object? sender, EventArgs e)
        {
            ClearanceDepartmentDto? selected = SelectedClearanceDepartment;

            if (selected is null)
            {
                MessageBox.Show(this, "Select a clearance department first.", "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = clearanceItem.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            bool created = await apiClient.AddClearanceItemAsync(selected.Id, new CreateClearanceItemDto
            {
                ClearanceDepartmentId = selected.Id,
                Name = name,
                IsRequired = true
            });

            if (!created)
            {
                MessageBox.Show(this, "Unable to add the clearance item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clearanceItem.Clear();
            int index = clearanceDepartments.SelectedIndex;
            clearanceDepartmentsData = await apiClient.GetAllClearanceDepartmentsAsync();
            LoadClearanceDepartments();

            if (index >= 0 && index < clearanceDepartments.Items.Count)
            {
                clearanceDepartments.SelectedIndex = index;
            }
        }

        private async void SaveClearanceSettings(object? sender, EventArgs e)
        {
            await UpsertSettingAsync("Clearance", "SequentialClearance", ToValue(sequentialClearance.Checked));
            await UpsertSettingAsync("Clearance", "AllowBypass", ToValue(bypassClearance.Checked));

            clearanceSettings = await apiClient.GetSettingsAsync("Clearance");

            MessageBox.Show(this, "Clearance settings saved.", "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ================= HELPERS =================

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
