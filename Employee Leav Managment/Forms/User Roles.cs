using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class User_Roles : Form
    {
        private readonly ApiClient apiClient;

        public User_Roles(ApiClient apiClient)
        {
            this.apiClient = apiClient;
            InitializeComponent();

            compStatus.SelectedIndex = 0;

            textBox1.TextChanged += UserRoleFilterChanged;
            compStatus.SelectedIndexChanged += UserRoleFilterChanged;
            button1.Click += CreateRoleButton_Click;
            Load += User_Roles_Load;
        }

        private async void User_Roles_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadRolesAsync();
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load roles. Is the API running?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadRolesAsync()
        {
            var roles = await apiClient.GetAllRolesAsync();
            var users = await apiClient.GetAllUsersAsync();
            var userRoles = await apiClient.GetAllUserRolesAsync();
            Dictionary<int, string> userNames = users.ToDictionary(user => user.Id, user => user.UserName);

            dataGridView1.Rows.Clear();

            foreach (RoleDto role in roles)
            {
                string assignedUsers = string.Join(", ", userRoles
                    .Where(userRole => userRole.RoleId == role.Id && userNames.ContainsKey(userRole.UserId))
                    .Select(userRole => userNames[userRole.UserId]));

                var permissions = await apiClient.GetPermissionsByRoleIdAsync(role.Id);
                string permissionNames = string.Join(", ", permissions.Select(permission => permission.Name));

                int rowIndex = dataGridView1.Rows.Add(
                    role.Name,
                    role.Key,
                    string.IsNullOrWhiteSpace(assignedUsers) ? "-" : assignedUsers,
                    string.IsNullOrWhiteSpace(permissionNames) ? "-" : permissionNames,
                    role.IsActive ? "Active" : "InActive",
                    "Edit");
                dataGridView1.Rows[rowIndex].Tag = role.IsActive ? "Active" : "InActive";
            }
        }

        private async void CreateRoleButton_Click(object? sender, EventArgs e)
        {
            using RoleDialog dialog = new();
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            bool created = await apiClient.CreateRoleAsync(new CreateRoleDto
            {
                Name = dialog.RoleName,
                Key = dialog.RoleKey
            });

            if (created)
            {
                await LoadRolesAsync();
            }
            else
            {
                MessageBox.Show(this, "Unable to create the role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UserRoleFilterChanged(object? sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();
            string? selectedStatus = compStatus.SelectedItem?.ToString();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string roleName = row.Cells[0].Value?.ToString() ?? string.Empty;
                string roleKey = row.Cells[1].Value?.ToString() ?? string.Empty;
                string status = row.Cells[4].Value?.ToString() ?? string.Empty;

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText)
                    || roleName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                    || roleKey.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
                bool matchesStatus = selectedStatus == "All Status" || status == selectedStatus;

                row.Visible = matchesSearch && matchesStatus;
            }
        }

        private sealed class RoleDialog : Form
        {
            private readonly TextBox roleNameTextBox = new();
            private readonly TextBox roleKeyTextBox = new();

            public RoleDialog()
            {
                Text = "Create Role";
                ClientSize = new Size(360, 160);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.CenterParent;

                AddField("Role name", roleNameTextBox, 20);
                AddField("Role key", roleKeyTextBox, 65);

                Button cancelButton = new()
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(180, 115),
                    Size = new Size(75, 28)
                };
                Button createButton = new()
                {
                    Text = "Create",
                    Location = new Point(265, 115),
                    Size = new Size(75, 28)
                };
                createButton.Click += CreateButton_Click;

                Controls.Add(cancelButton);
                Controls.Add(createButton);
                AcceptButton = createButton;
                CancelButton = cancelButton;
            }

            public string RoleName => roleNameTextBox.Text.Trim();
            public string RoleKey => roleKeyTextBox.Text.Trim();

            private void AddField(string labelText, TextBox textBox, int top)
            {
                Controls.Add(new Label
                {
                    AutoSize = true,
                    Location = new Point(20, top + 4),
                    Text = labelText
                });
                textBox.Location = new Point(125, top);
                textBox.Size = new Size(215, 23);
                Controls.Add(textBox);
            }

            private void CreateButton_Click(object? sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(RoleName) || string.IsNullOrWhiteSpace(RoleKey))
                {
                    MessageBox.Show(this, "Role name and key are required.", "Create Role", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
