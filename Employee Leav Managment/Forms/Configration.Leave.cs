using System;
using System.Threading.Tasks;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Configration
    {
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

            if (updated)
            {
                Ui.ShowInfo(this, "Leave settings saved.", "Configuration");
            }
            else
            {
                Ui.ShowError(this, "Unable to save leave settings.", "Configuration");
            }
        }
    }
}
