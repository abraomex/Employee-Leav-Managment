using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Configration
    {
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
                    Ui.ShowError(this, "Unable to create the approval workflow.");
                    return;
                }

                workflows = await apiClient.GetAllApprovalWorkflowsAsync();
                workflow = workflows.FirstOrDefault(item => item.LeaveTypeId == leaveType.Id);
            }

            if (workflow is null)
            {
                Ui.ShowError(this, "Unable to locate the approval workflow.");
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

            Ui.ShowInfo(this, "Approval workflow saved.", "Configuration");
        }
    }
}
