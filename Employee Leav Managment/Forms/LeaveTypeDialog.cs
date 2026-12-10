using System;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    internal sealed class LeaveTypeDialog : Form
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
}
