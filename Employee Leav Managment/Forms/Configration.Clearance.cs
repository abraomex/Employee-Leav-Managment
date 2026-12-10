using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class Configration
    {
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
                Ui.ShowError(this, "Unable to add the clearance department. It may already exist.");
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
                Ui.ShowError(this, "Unable to add the clearance item.");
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

            Ui.ShowInfo(this, "Clearance settings saved.", "Configuration");
        }
    }
}
